using Domain_lib.Postgre;
using System.Xml.Linq;

namespace Application_lib
{
    public interface IPostgreSQLRepository
    {
        /// <summary>
        /// Получить данные из postgres в виде XDocument
        /// </summary>
        /// <param name="postgresFunction">Функция для вызова</param>
        /// <returns>XML</returns>
        Task<XDocument?> GetResultAsXDocument(PostgresFunction postgresFunction);

        /// <summary>
        /// Получить данные из postgres в виде строки
        /// </summary>
        /// <param name="postgresFunction">Функция для вызова</param>
        /// <returns>Строка</returns>
        Task<string?> GetResultAsString(PostgresFunction postgresFunction);
    }
}
