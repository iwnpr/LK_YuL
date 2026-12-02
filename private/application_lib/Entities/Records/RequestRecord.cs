using application_lib.Entities.Enums;
using System.Xml;
using System.Xml.Linq;

namespace application_lib.Entities.Records
{
    public record RequestRecord
    {
        /// <summary>
        /// Идентификатор запроса
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Дата создания
        /// </summary>
        public DateTime Inserted { get; set; }

        /// <summary>
        /// Идентификатор организации
        /// </summary>
        public string Organization { get; set; }

        /// <summary>
        /// Идентификатор пользователя
        /// </summary>
        public string User { get; set; }

        /// <summary>
        /// Субъект запроса
        /// </summary>
        public string Subject { get; set; } = string.Empty;

        /// <summary>
        /// Статус запроса
        /// </summary>
        public RequestStatus Status { get; set; }

        internal string? SubjectReadError { get; }

        public RequestRecord(long id, DateTime inserted, string? subject, RequestStatus status, string org, string user)
        {
            Id = id;
            Inserted = inserted;
            Organization = org;
            User = user; 
            Subject = GetRequest(subject, out var error);
            SubjectReadError = error;
            Status = status;
        }

        private static string GetRequest(string? xml, out string? error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(xml))
            {
                error = "Пустой XML запроса";
                return "—";
            }

            XDocument request;
            try
            {
                request = XDocument.Parse(xml);
            }
            catch (XmlException)
            {
                error = "Некорректный XML запроса";
                return "—";
            }

            var body = request.Root?.Element("BODY") ?? request.Root?.Element("Запрос");
            string? subject = null;
            if (body?.Element("NaturalPersonSubject") is XElement person)
            {
                var title = person.Element("Title");
                if (!string.IsNullOrWhiteSpace(title?.Attribute("LastName")?.Value)
                    && !string.IsNullOrWhiteSpace(title?.Attribute("FirstName")?.Value))
                    subject = JoinName(title.Attribute("LastName")?.Value,
                        title.Attribute("FirstName")?.Value, title.Attribute("MiddleName")?.Value);
            }
            else if (body?.Element("LegalPersonSubject") is XElement legalPerson)
            {
                var name = legalPerson.Element("Title")?.Element("Name");
                subject = name?.Attribute("FullName")?.Value;
                if (string.IsNullOrWhiteSpace(subject))
                    subject = name?.Attribute("ShortName")?.Value;
            }
            else if (body?.Element("Contract") is XElement contract)
            {
                subject = contract.Element("Uid")?.Value;
            }
            else
            {
                var name = body?.Element("Субъект")?.Element("ФИО");
                if (!string.IsNullOrWhiteSpace(name?.Element("Имя")?.Value))
                    subject = JoinName(name.Element("Фамилия")?.Value,
                        name.Element("Имя")?.Value, name.Element("Отчество")?.Value);
            }

            if (!string.IsNullOrWhiteSpace(subject)) return subject;

            error = "В XML запроса отсутствуют данные субъекта или формат не поддерживается";
            return "—";
        }

        private static string JoinName(params string?[] parts) =>
            string.Join(" ", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
    }
}
