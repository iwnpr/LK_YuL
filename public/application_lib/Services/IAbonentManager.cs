
using application_lib.Entities;
using legal_persons_lib.Entities;
using legal_persons_lib.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using qbch_lib;
using qbch_lib.Entities;
using System.Linq;

namespace application_lib.Services
{
    public interface IAbonentManager
    {
        /// <summary>
        /// Получение параметров абонента по id
        /// </summary>
        /// <param name="id">Идентификатор абонента</param>
        /// <returns></returns>
        Task<DBAbonent?> GetAsync(int id);

        /// <summary>
        /// Плучение списка абонентов
        /// </summary>
        /// <returns></returns>
        Task<List<DBAbonent>> GetListAsync();

        /// <summary>
        /// Полечение списка отпечатков сертификатов абонентов
        /// </summary>
        /// <param name="id">Идентификатор абонента</param>
        /// <returns>Список сертификатов абонента</returns>
        Task<List<DBAbonentCertificate>> GetCertificatesAsync(int id);

        Task<List<DBUserType>> GetUserTypesAsync();

        Task<List<DBMethod>> GetMethodsAsync();

        Task<List<DBPermission>> GetPermissionsAsync(int id);

        Task<Answer> InsertAbonentAsync(DBAbonent abonent, List<DBPermission> permissions);

        Task<Answer> UpdateAbonentAsync(DBAbonent abonent, List<DBPermission> permissions);
        
        Task<Answer> InsertThumbprintAsync(DBAbonentCertificate thumbprint);
        
        Task<Answer> UpdateThumbprintAsync(DBAbonentCertificate thumbprint);


    }

    public class AbonentManager : IAbonentManager
    {
        private readonly IDbContextFactory<BureauQBCHContext> _dbFactory;
        private readonly ILogger<AbonentManager> logger;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="dbFactory"></param>
        /// <param name="logger"></param>
        public AbonentManager(IDbContextFactory<BureauQBCHContext> dbFactory, ILogger<AbonentManager> logger)
        {
            _dbFactory = dbFactory;
            this.logger = logger;
        }

        /// <inheritdoc/>>       
        public async Task<DBAbonent?> GetAsync(int id)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                return await db.Abonents.FirstOrDefaultAsync(item => item.KeyId.Equals(id));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка поиска абонента (Id={AbonentId}) в базе данных КБКИ", id);
                return null;
            }
        }

        public async Task<List<DBAbonentCertificate>> GetCertificatesAsync(int id)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                return await db.Certificates.Where(item => item.AbonentKeyId.Equals(id)).ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка получения списка сертификатов абонента (Id={AbonentId}) из базы данных КБКИ", id);
                return new();
            }
        }

        /// <inheritdoc/>>
        public async Task<List<DBAbonent>> GetListAsync()
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                return await db.Abonents.ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка получения списка абонентов из базы данных КБКИ");
                return new();
            }
        }

        /// <inheritdoc/>>
        public async Task<List<DBMethod>> GetMethodsAsync()
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                return await db.Methods.ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка получения списка методов КБКИ из базы данных");
                return new();
            }
        }

        public async Task<List<DBPermission>> GetPermissionsAsync(int id)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                return await db.Permissions.Where(item => item.AbonentsKeyId.Equals(id)).ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка получения прав доступа абонента (Id={AbonentId}) из базы данных КБКИ", id);
                return new();
            }
        }

        /// <inheritdoc/>>
        public async Task<List<DBUserType>> GetUserTypesAsync()
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                return await db.UserTypes.ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка получения списка типов пользователей из базы данных КБКИ");
                return new();
            }
        }

        public async Task<Answer> InsertThumbprintAsync(DBAbonentCertificate thumbprint)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                await db.Certificates.AddAsync(thumbprint);

                if (await db.SaveChangesAsync() > 0)
                {
                    logger.LogInformation("Добавлен отпечаток сертификата {Thumbprint} для абонента (Id={AbonentId})", thumbprint.Thumbprint, thumbprint.AbonentKeyId);
                    return new(200, "Сертификат абонента успешно добавлен");
                }

                return new(500, "При добавлении сертификата абонента произошла ошибка");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка добавления отпечатка сертификата {Thumbprint} для абонента (Id={AbonentId}) в базу данных КБКИ", thumbprint.Thumbprint, thumbprint.AbonentKeyId);
                return new (500, "При добавлении сертификата абонента произошла ошибка");
            }
        }

        public async Task<Answer> UpdateThumbprintAsync(DBAbonentCertificate thumbprint)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                db.Entry(thumbprint).State = EntityState.Modified;

                if (await db.SaveChangesAsync() > 0)
                {
                    logger.LogInformation("Обновлен отпечаток сертификата {Thumbprint} абонента (Id={AbonentId})", thumbprint.Thumbprint, thumbprint.AbonentKeyId);
                    return new(200, "Сертификат абонента успешно добавлен");
                }

                return new(500, "При добавлении сертификата абонента произошла ошибка");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка обновления отпечатка сертификата {Thumbprint} абонента (Id={AbonentId}) в базе данных КБКИ", thumbprint.Thumbprint, thumbprint.AbonentKeyId);
                return new(500, "При добавлении сертификата абонента произошла ошибка");
            }
        }

        public async Task<Answer> InsertAbonentAsync(DBAbonent abonent, List<DBPermission> permissions)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                await db.Abonents.AddAsync(abonent);

                if (!(await db.SaveChangesAsync() > 0))
                    return new(500, "При добавлении абонента произошла ошибка");

                permissions.ForEach(item => item.AbonentsKeyId = abonent.KeyId);
                await db.Permissions.AddRangeAsync(permissions);

                if (!(await db.SaveChangesAsync() > 0))
                    return new(300, $"Новый абонент {abonent.ShortName} успешно добавлен, но при установке прав доступа произошла ошибка");

                logger.LogInformation("Добавлен новый абонент {ShortName} (Id={AbonentId}), установлены права доступа", abonent.ShortName, abonent.KeyId);

                return new(200, $"Новый абонент {abonent.ShortName} успешно добавлен");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка добавления абонента {ShortName} в базу данных КБКИ", abonent.ShortName);
                return new(500, "При добавлении абонента произошла ошибка");
            }
        }

        public async Task<Answer> UpdateAbonentAsync(DBAbonent abonent, List<DBPermission> permissions)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                db.Entry(abonent).State = EntityState.Modified;

                List<DBPermission> _accesses = permissions.Where(_item => _item.KeyId.Equals(0)).ToList();

                await db.Permissions.AddRangeAsync(_accesses);

                permissions.Where(item => !item.KeyId.Equals(0)).ForEach(_item => { db.Entry(_item).State = EntityState.Modified; });

                if (!(await db.SaveChangesAsync() > 0))
                    return new(500, $"При обновлении абонента {abonent.ShortName} произошла ошибка");

                logger.LogInformation("Обновлены данные абонента {ShortName} (Id={AbonentId}), включая права доступа", abonent.ShortName, abonent.KeyId);

                return new(200, $"Данные абонента {abonent.ShortName} успешно обновлены");

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка обновления данных абонента {ShortName} (Id={AbonentId}) в базе данных КБКИ", abonent.ShortName, abonent.KeyId);
                return new(500, "При добавлении абонента произошла ошибка");
            }
        }
    }
}
