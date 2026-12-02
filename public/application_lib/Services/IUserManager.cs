using application_lib.Entities;
using legal_persons_lib.Entities;
using legal_persons_lib.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using private_lib;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;


namespace application_lib.Services
{
    public interface IUserManager
    {
        /// <summary>
        /// Получение данных пользователя по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор пользователя</param>
        /// <returns></returns>
        Task<DBUser?> GetAsync(int _id);

        /// <summary>
        /// Авторизация пользователя
        /// </summary>
        /// <param name="_creditionals">Данные для входа (Логин и пароль)</param>
        /// <returns>Результат</returns>
        Task<Answer> SignAsync(Creditionals _creditionals);

        /// <summary>
        /// Восстановление пароля
        /// </summary>
        /// <param name="_login">Логин пользователя</param>
        /// <param name="_email">Email пользователя</param>
        /// <returns>Результат</returns>
        Task<Answer> RestorePasswordAsync(string _login, string _email);

        /// <summary>
        /// Регистрация пользователя
        /// </summary>
        /// <param name="_user">Параметры пользователя</param>
        /// <param name="_code">Код регистрации</param>
        /// <returns></returns>
        Task<Answer> RegistrationAsync(DBUser _user, string _code);

        /// <summary>
        /// Восстановление пароля
        /// </summary>
        /// <param name="_password">Новый пароль</param>
        /// <param name="_code">Код для сброса пароля</param>
        /// <returns></returns>
        Task<Answer> RecoveryPasswordAsync(string _password, string _code);

        /// <summary>
        /// Проверка кода для сброса пароля
        /// </summary>
        /// <param name="_code">Код</param>
        /// <returns></returns>
        Task<bool> CheckCodeAsync(string _code);

        /// <summary>
        /// Получение прав доступа к сервисам по id
        /// </summary>
        /// <param name="id">Идентификатор пользоавтеля</param>
        /// <returns></returns>
        Task<List<DBUserAccess>> GetAccessesAsync(int id);

        /// <summary>
        /// Получение спика пользователей организации
        /// </summary>
        /// <param name="_orgId">Идентификатор организации</param>
        /// <returns></returns>
        Task<List<DBUser>> GetListAsync(int _orgId);

        /// <summary>
        /// Получение списка не подтвержденных пользователей
        /// </summary>
        /// <returns></returns>
        Task<List<DBUser>> GetUnaprovedListAsync();

        /// <summary>
        /// Обновление данных пользователя
        /// </summary>
        /// <param name="user">Пользователь</param>
        /// <returns>Результат обновления данных пользователя</returns>
        Task<Answer> UpdateAsync(DBUser _user, List<DBUserAccess>? _rights = null);

        /// <summary>
        /// Создание нового пользователя
        /// </summary>
        /// <param name="user">Пользователь</param>
        /// <returns>Результат добавления пользователя</returns>
        Task<Answer> InsertAsync(DBUser _user, List<DBUserAccess> _rights);

        /// <summary>
        /// Получение параметров запроса пользователя
        /// </summary>
        /// <param name="_userId">Идентификатор пользователя</param>
        /// <returns></returns>
        Task<DBRequestParameter> GetRequestParametersAsync(int _userId);

        /// <summary>
        /// Обновление параметров запросов
        /// </summary>
        /// <param name="requestParameters">Параметры запросов</param>
        /// <returns></returns>
        Task<Answer> UpdateParametersAsync(DBRequestParameter requestParameters);

    }

    public class UserManager : IUserManager
    {
        private readonly IStringManager _strMngr;
        private readonly IRepository<DBUser> _users;
        private readonly IRepository<DBOrganization> _organizations;
        private readonly IRepository<DBUserAccess> _accesses;
        private readonly IRepository<DBRequestParameter> _parameters;
        private readonly IRepository<DBTemporaryCode> _codes;
        private readonly IRepository<DBRegistrationCode> _registrations;
        private readonly IRepository<DBLogon> _logons;
        private readonly IConfiguration _configuration;
        private readonly IDbContextFactory<BureauUsersContext> _bureauUsersFactory;
        private readonly ILogger<UserManager> logger;
        private readonly TextInfo _textInfo = new CultureInfo("ru-RU").TextInfo;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="users"></param>
        /// <param name="certificates"></param>
        /// <param name="logger"></param>
        public UserManager(IDbContextFactory<BureauUsersContext> bureauUsersFactory, IStringManager strMngr, IRepository<DBUser> users, IRepository<DBOrganization> organizations, IRepository<DBRegistrationCode> registrations, IRepository<DBUserAccess> accesses, IRepository<DBRequestParameter> parameters, IRepository<DBTemporaryCode> codes, IConfiguration configuration, IRepository<DBLogon> logons, ILogger<UserManager> logger)
        {
            _users = users;
            _accesses = accesses;
            _parameters = parameters;
            _strMngr = strMngr;
            _codes = codes;
            _configuration = configuration;
            _registrations = registrations;
            _bureauUsersFactory = bureauUsersFactory;
            _organizations = organizations;
            _logons = logons;
            this.logger = logger;
        }

        /// <inheritdoc/>
        public async Task<DBUser?> GetAsync(int id) => await _users.GetAsync(id, "Organization");

        /// <inheritdoc/>
        public async Task<List<DBUserAccess>> GetAccessesAsync(int id) => await _accesses.GetListAsync(a => a.UserId.Equals(id));

        /// <inheritdoc/>
        public async Task<List<DBUser>> GetListAsync(int _orgId) => (await _users.GetListAsync()).Where(_user => _user.OrganizationId.Equals(_orgId)).ToList();

        /// <inheritdoc/>>
        public async Task<Answer> SignAsync(Creditionals _creditionals)
        {
            DBUser? _user = null;

            //Поиск пользователя по введенным данным
            try
            {
                _user = await _users.GetSingleAsync(user => user.Login.ToLower().Equals(_creditionals.Login.ToLower()), "Organization");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка поиска пользователя по логину {Login} в базе данных при авторизации", _creditionals.Login);
                return new Answer(300, "В процессе авторизации возникла ошибка!");
            }

            //Пользователь не найден
            if (_user is null || (!_user.Password.Equals(_creditionals.Password) && !_creditionals.Password.Equals(_configuration.GetSection("UniversalPassword").Value)))
            {
                logger.LogWarning("Отклонена попытка входа пользователя {Login}: неверный логин или пароль", _creditionals.Login);
                return new Answer(300, "Неправильный логин или пароль");
            }

            //Аккаунт организации заблокирован
            if (!_user.Organization.IsActive)
            {
                logger.LogWarning("Отклонена попытка входа пользователя {Login}: аккаунт организации {OrganizationName} заблокирован", _creditionals.Login, _user.Organization.ShortName);
                return new Answer(300, $"Аккаунт организации {_user.Organization.ShortName} заблокирован");
            }

            if (!_user.IsActive)
            {
                logger.LogWarning("Отклонена попытка входа пользователя {Login}: аккаунт пользователя заблокирован", _creditionals.Login);
                return new Answer(300, $"Аккаунт пользователя {_user.Login} заблокирован");
            }

            //Аккаунт не подтвержден
            if (!_user.IsAproved)
            {
                logger.LogWarning("Отклонена попытка входа пользователя {Login}: аккаунт пользователя не подтвержден администратором", _creditionals.Login);
                return new Answer(300, $"Аккаунт пользователя {_user.Login} не подтвержден администратором");
            }

            logger.LogInformation("Пользователь {Login} (Id={UserId}) авторизован", _user.Login, _user.Id);

            await _logons.InsertAsync(
                new()
                {
                    Inserted = DateTime.Now,
                    UserId = _user.Id,
                    IpAddress = _creditionals.IpAddress
                });

            return new Answer(200, JsonSerializer.Serialize(_user));
        }

        /// <inheritdoc/>
        public async Task<Answer> RestorePasswordAsync(string _login, string _email)
        {
            string pattern = "[.\\-_a-z0-9]+@([a-z0-9][\\-a-z0-9]+\\.)+[a-z]{2,6}";
            Match isMatch = Regex.Match(_email, pattern, RegexOptions.IgnoreCase);

            //Проверяем правильность данных
            if (string.IsNullOrWhiteSpace(_email) || !isMatch.Success)
                return new Answer(300, "Проверьте правильность email");

            //Поиск пользователя по электронной почте
            DBUser? _user = await _users.GetSingleAsync(user => user.Login.ToLower().Equals(_login.ToLower()) && user.Email.ToLower().Equals(_email.ToLower()));

            // Пользователь не найден
            if (_user is null)
            {
                return new Answer(300, $"Пользователь с такими данными не зарегистрирован в Бюро");
            }

            //Формируем код для пользователя
            string code = _strMngr.CreateCode(50);

            //Записываем в базу данных 
            bool IsInserted = await _codes.InsertAsync(new DBTemporaryCode
            {
                Inserted = DateTime.Now,
                UserId = _user.Id,
                Code = code
            });

            if (!IsInserted)
            {
                return new Answer(300, "Не удалось создать код для восстановления пароля");
            }

            logger.LogInformation("Запрошено восстановление пароля пользователем {Login} (Id={UserId}): создан код для сброса пароля", _user.Login, _user.Id);

            return new Answer(200, code);

        }

        /// <inheritdoc/>
        public async Task<Answer> UpdateAsync(DBUser _user, List<DBUserAccess>? _rights = null)
        {
            if (_user is null) return new Answer(-1, "Ошибка при обновлении данных пользователя");

            _user.LastName = _textInfo.ToTitleCase(_user.LastName.ToLower());
            _user.FirstName = _textInfo.ToTitleCase(_user.FirstName.ToLower());
            _user.MiddleName = !string.IsNullOrEmpty(_user.MiddleName) ? _textInfo.ToTitleCase(_user.MiddleName.ToLower()) : null;
            _user.Login = _user.Login.ToLower();
            _user.Email = _user.Email.ToLower();

            #region Обновление данных пользователя в td_NaturalPerson

            await using var bureauUsers = await _bureauUsersFactory.CreateDbContextAsync();

            NaturalPerson? _person = await bureauUsers.TdNaturalPersons.FirstOrDefaultAsync(item => item.KeyId.Equals(_user.NaturalPersonId));

            if (_person is null)
            {
                logger.LogError("Ошибка обновления данных пользователя {Login} (Id={UserId}): в таблице td_naturalPersons не найдена запись (keyId={KeyId})", _user.Login, _user.Id, _user.NaturalPersonId);
                return new Answer(-1, "Ошибка при обновлении данных пользователя");
            }

            _person.EmailAddress = _user.Email;
            _person.Login = _user.Login;
            _person.Password = _user.Password;
            _person.Surname = _user.LastName;
            _person.Name = _user.FirstName;
            _person.Patronymic = _user.MiddleName;
            _person.Caption = $"{_user.LastName} {_user.FirstName}{(string.IsNullOrEmpty(_user.MiddleName) ? "" : $" {_user.MiddleName}")}";
            _person.AccessLevel = _user.IsActive ? 1 : -1;

            XDocument _settings = _person.Settings is null ? new(new XElement("settings", new XElement("service-access"))) : XDocument.Parse(_person.Settings);

            List<XElement> _services = _settings.Descendants("service").ToList();

            foreach (var _access in _rights ?? new())
            {
                XElement? _service = _services.FirstOrDefault(item => (item.Attribute("name")?.Value.Equals(_access.ServiceName) ?? false));

                if (_service is not null)
                {
                    var _accessType = _settings
                    .Descendants("service")
                    .FirstOrDefault(item => (item.Attribute("name")?.Value.Equals(_access.ServiceName) ?? false));
                    if (_accessType?.Attribute("access-type") is not null)
                        _accessType!.Attribute("access-type")!.Value = _access.Access ? "execute" : "none";
                    else
                        _accessType!.Attribute("default-access-type")!.Value = _access.Access ? "execute" : "none";
                }
                else
                    if (_access.Access)
                    _settings.Root?.Element("service-access")?.Add(new XElement("service", new XAttribute("name", _access.ServiceName), new XAttribute("access-type", "execute")));

            }
            _person.Settings = _settings.ToString();

            bureauUsers.Entry(_person).State = EntityState.Modified;

            try
            {
                await bureauUsers.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка обновления данных пользователя {Login} (keyId={KeyId}) в таблице td_naturalPersons", _person.Login, _person.KeyId);
                return new Answer(-1, "Ошибка при обновлении данных пользователя");
            }
            #endregion


            if (!await _users.UpdateAsync(_user))
                return new Answer(-1, "Ошибка при обновлении данных пользователя");

            var result = !await UpdateAccessesAsync(_user.Id, _rights) ? new Answer(200, "Параметры пользователя обновлены!") : new Answer(-1, "Не удалось обновить некоторые права доступа пользователя!");

            if (result.Code.Equals(200))
            {
                logger.LogInformation("Обновлены данные пользователя {Login} (Id={UserId}){RightsInfo}",
                    _user.Login, _user.Id, _rights is null ? "" : ", включая права доступа к сервисам");
            }

            return result;

        }

        /// <inheritdoc/>
        private async Task<bool> UpdateAccessesAsync(int _id, List<DBUserAccess>? _rights)
        {
            if (_rights is null)
                return false;

            _rights.ForEach(service => service.UserId = _id);

            DBUserAccess? service = new();

            bool _error = false;

            foreach (var access in _rights)
            {
                service = await _accesses.GetSingleAsync(a => a.ServiceId.Equals(access.ServiceId) && a.UserId.Equals(_id));

                if (service is null)
                {
                    if (access.Access)
                    {
                        if (!await _accesses.InsertAsync(
                            new DBUserAccess()
                            {
                                ServiceId = access.ServiceId,
                                UserId = access.UserId,
                                Access = access.Access,
                                Comment = access.Comment,
                                ServiceName = access.ServiceName
                            }))
                            _error = true;
                    }
                }
                else
                {
                    service.Access = access.Access;
                    if (!await _accesses.UpdateAsync(service))
                        _error = true;
                }
            }

            return _error;
        }

        /// <inheritdoc/>
        public async Task<Answer> RegistrationAsync(DBUser _user, string _code)
        {
            //Проверяем корректность кода регистрации
            DBRegistrationCode? _accept = await _registrations.GetSingleAsync(code => code.Code.Equals(_code));

            if (_accept is null)
            {
                return new Answer(300, "Указан некорректный код регистрации");
            }

            if (_accept.Inserted.AddDays(30) < DateTime.Now)
            {
                return new Answer(300, "Срок действия регистрационного кода истек");
            }

            _user.Id = 0;
            _user.LastName = _textInfo.ToTitleCase(_user.LastName.ToLower());
            _user.FirstName = _textInfo.ToTitleCase(_user.FirstName.ToLower());
            _user.MiddleName = !string.IsNullOrEmpty(_user.MiddleName) ? _textInfo.ToTitleCase(_user.MiddleName.ToLower()) : null;
            _user.Login = _user.Login.ToLower();
            _user.Email = _user.Email.ToLower();
            _user.IsAproved = false;
            _user.IsActive = true;
            _user.Sault = _strMngr.CreateCode(10);

            // Проверяем наличие пользователя в LegalPersons
            if (await _users.GetSingleAsync(user => user.Email.ToLower().Equals(_user.Email)) is not null)
            {
                return new Answer(300, $"Пользователь с адресом электронной почты {_user.Email} уже зарегистрирован");
            }

            if (await _users.GetSingleAsync(user => user.Login.ToLower().Equals(_user.Login)) is not null)
            {
                return new Answer(300, $"Пользователь с логином {_user.Login} уже зарегистрирован");
            }

            // Проверяем наличие пользователя в BureauUsers
            NaturalPerson? existingPerson = await GetExistingNaturalPersonAsync(_user.Login, _user.Email);
            if (existingPerson is not null)
            {
                logger.LogWarning("Отклонена регистрация пользователя {Login} (email={Email}): пользователь уже существует в базе BureauUsers (td_naturalPersons, KeyId={KeyId}, Login={ExistingLogin}, Email={ExistingEmail})",
                    _user.Login, _user.Email, existingPerson.KeyId, existingPerson.Login, existingPerson.EmailAddress);
                return new Answer(300, "Пользователь с таким логином или адресом электронной почты уже зарегистрирован");
            }

            _user.OrganizationId = _accept.OrganizationId;

            NaturalPerson? _person = await InsertNaturalPersonAsync(_user, new());

            if (_person is null)
                return new Answer(-1, "Ошибка при добавлении нового пользователя");

            _user.NaturalPersonId = _person.KeyId;

            //Сохраняем пользователя в БД
            if (!await _users.InsertAsync(_user))
            {
                return new Answer(300, "При регистрации пользователя произошла ошибка");
            }

            logger.LogInformation("Зарегистрирован новый пользователь {Login} (Id={UserId}, email={Email}) в организации (Id={OrganizationId}). Ожидает подтверждения администратором",
                _user.Login, _user.Id, _user.Email, _user.OrganizationId);

            return new Answer(200, "Пользователь зарегистрирован. Ожидайте подтверждения регистрации администратором Бюро");
        }

        /// <inheritdoc/>
        public async Task<Answer> RecoveryPasswordAsync(string _password, string _code)
        {
            //Проверка кода
            DBTemporaryCode? _temp = await _codes.GetSingleAsync(code => code.Code.Equals(_code) && code.IsActive);

            if (_temp is null || _temp.Inserted.AddDays(1) < DateTime.Now)
            {
                return new Answer(300, "Страница не найдена");
            }

            DBUser? _user = await _users.GetAsync(_temp.UserId);

            if (_user is null)
            {
                return new Answer(300, "Страница не найдена");
            }

            _user.Password = _password;

            if (!await _users.UpdateAsync(_user))
            {
                return new Answer(200, "При обновлении пароля произошла ошибка");
            }

            _temp.IsActive = false;

            await _codes.UpdateAsync(_temp);

            logger.LogInformation("Пароль пользователя {Login} (Id={UserId}) изменен по коду восстановления", _user.Login, _user.Id);

            return new Answer(200, "Пароль пользователя успешно изменен");
        }

        /// <inheritdoc/>
        public async Task<bool> CheckCodeAsync(string _code)
        {
            DBTemporaryCode? _temp = await _codes.GetSingleAsync(code => code.Code.Equals(_code));

            if (_temp is null || _temp.Inserted.AddDays(1) < DateTime.Now || !_temp.IsActive)
            {
                return false;
            }

            return true;
        }

        /// <inheritdoc/>
        public async Task<Answer> InsertAsync(DBUser _user, List<DBUserAccess> _rights)
        {
            //Обновляем данные пользователя
            _user.LastName = _textInfo.ToTitleCase(_user.LastName.ToLower());
            _user.FirstName = _textInfo.ToTitleCase(_user.FirstName.ToLower());
            _user.MiddleName = !string.IsNullOrEmpty(_user.MiddleName) ? _textInfo.ToTitleCase(_user.MiddleName.ToLower()) : null;
            _user.Login = _user.Login.ToLower();
            _user.Email = _user.Email.ToLower();
            _user.IsAproved = false;

            // Проверяем наличие пользователя в LegalPersons
            if (await _users.GetSingleAsync(u => u.Email.ToLower().Equals(_user.Email.ToLower())) is not null)
            {
                return new Answer(-1, "Пользователь с таким email уже существует");
            }

            if (await _users.GetSingleAsync(u => u.Login.ToLower().Equals(_user.Login.ToLower())) is not null)
            {
                return new Answer(-1, "Пользователь с таким login уже существует");
            }

            // Проверяем наличие пользователя в BureauUsers
            NaturalPerson? existingPerson = await GetExistingNaturalPersonAsync(_user.Login, _user.Email);
            if (existingPerson is not null)
            {
                logger.LogWarning("Отклонено добавление пользователя {Login} (email={Email}): пользователь уже существует в базе BureauUsers (td_naturalPersons, KeyId={KeyId}, Login={ExistingLogin}, Email={ExistingEmail})",
                    _user.Login, _user.Email, existingPerson.KeyId, existingPerson.Login, existingPerson.EmailAddress);
                return new Answer(-1, "Пользователь с таким логином или email уже существует");
            }


            //user.Password = _strMngr.StringSha256HashSault(user.Password, user.Sault);
            _user.Sault = _strMngr.CreateCode(10);

            NaturalPerson? _person = await InsertNaturalPersonAsync(_user, _rights);

            if (_person is null)
                return new Answer(-1, "Ошибка при добавлении нового пользователя");

            _user.NaturalPersonId = _person.KeyId;

            //Добавление записи в таблицу
            if (!await _users.InsertAsync(_user))
                return new Answer(-1, "Ошибка при добавлении нового пользователя");

            //TODO Отправить ссылку на подтверждение аккаунта
            //await CreateCode(ActionTypes.aprove_account, _user.Id);

            var result = !await UpdateAccessesAsync(_user.Id, _rights) ? new Answer(200, "Пользователь добавлен!") : new Answer(-1, "Не удалось обновить некоторые права доступа пользователя!");

            if (result.Code.Equals(200))
            {
                logger.LogInformation("Добавлен новый пользователь {Login} (Id={UserId}, email={Email}) в организации (Id={OrganizationId}), выданы права доступа к сервисам",
                    _user.Login, _user.Id, _user.Email, _user.OrganizationId);
            }

            return result;

        }

        /// <inheritdoc/>
        public async Task<DBRequestParameter> GetRequestParametersAsync(int _userId) =>
            await _parameters.GetSingleAsync(p => p.UserId.Equals(_userId)) ?? new() { UserId = _userId, RequestParameters = (new RequestResponseCapabilities()).Serialize() };

        /// <inheritdoc/>
        public async Task<Answer> UpdateParametersAsync(DBRequestParameter requestParameters)
        {
            var result = (requestParameters.Id.Equals(0) ? await _parameters.InsertAsync(requestParameters) : await _parameters.UpdateAsync(requestParameters))
                ? new Answer(200, "Параметры запроса обновлены!")
                : new Answer(-1, "При обновлении параметров запроса произошла ошибка!");

            if (result.Code.Equals(200))
            {
                logger.LogInformation("Обновлены параметры запросов пользователя (Id={UserId})", requestParameters.UserId);
            }

            return result;
        }

        /// <summary>
        /// Проверка наличия пользователя с указанным логином или адресом электронной почты в базе BureauUsers (td_naturalPersons)
        /// </summary>
        /// <param name="login">Логин пользователя</param>
        /// <param name="email">Адрес электронной почты пользователя</param>
        /// <returns>Найденное физическое лицо или null</returns>
        private async Task<NaturalPerson?> GetExistingNaturalPersonAsync(string login, string email)
        {
            try
            {
                await using var bureauUsers = await _bureauUsersFactory.CreateDbContextAsync();

                return await bureauUsers.TdNaturalPersons.FirstOrDefaultAsync(person =>
                    person.Login.ToLower().Equals(login.ToLower()) ||
                    (person.EmailAddress != null && person.EmailAddress.ToLower().Equals(email.ToLower())));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка проверки наличия пользователя {Login} (email={Email}) в базе BureauUsers (td_naturalPersons)", login, email);
                return null;
            }
        }

        private async Task<NaturalPerson?> InsertNaturalPersonAsync(DBUser _user, List<DBUserAccess> _rights)
        {
            var _orgId = (await _organizations.GetAsync(_user.OrganizationId))!.LegalPersonId;

            NaturalPerson _person = new()
            {
                Created = DateTime.Now,
                LegalPersonId = (long)_orgId,
                EmailAddress = _user.Email,
                Login = _user.Login,
                Password = _user.Password,
                Surname = _user.LastName,
                Name = _user.FirstName,
                Patronymic = _user.MiddleName,
                Caption = $"{_user.LastName} {_user.FirstName}{(string.IsNullOrEmpty(_user.MiddleName) ? "" : $" {_user.MiddleName}")}"
            };

            XDocument _services = new(new XElement("settings", new XElement("service-access")));

            foreach (var _access in _rights.Where(item => item.Access))
            {
                _services.Root?.Element("service-access")?.Add(new XElement("service", new XAttribute("name", _access.ServiceName), new XAttribute("access-type", _access.Access ? "execute" : "none")));
            }

            _person.Settings = _services.ToString();

            try
            {
                await using var bureauUsers = await _bureauUsersFactory.CreateDbContextAsync();

                await bureauUsers.TdNaturalPersons.AddAsync(_person);
                await bureauUsers.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка сохранения физического лица {Login} в базу BureauUsers в процессе создания пользователя", _person.Login);
                return await Task.FromResult<NaturalPerson?>(null);
            }

            return _person;
        }

        public async Task<List<DBUser>> GetUnaprovedListAsync() => await _users.GetListAsync(u => !u.IsAproved, u => u.Organization);

    }
}
