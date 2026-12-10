using Microsoft.Extensions.Configuration;

namespace Adapters_lib
{
    /// <summary>
    /// Справочник функций
    /// </summary>
    public class NpgSqlFunctionsService
    {
        /// <summary>
        /// Сконструктор
        /// </summary>
        /// <param name="config">Конфигурация</param>
        public NpgSqlFunctionsService(IConfiguration config)
        {
            Functions = new()
            {
                {"CreditReportForCBRF", $"select {config["StoredProcedures:CreditReportForCBRF"]}" },
                {"CreditReportNew", $"select {config["StoredProcedures:CreditReportNew"]}" },
                {"CreditReportNewByBsId", $"select {config["StoredProcedures:CreditReportNewByBsId"]}" },
                {"GetBsIdByRequest", $"select {config["StoredProcedures:GetBsIdByRequest"]}" },
                {"GetObligationInfo", $"select {config["StoredProcedures:GetObligationInfo"]}" },
                {"GetCBMailStatus", $"select {config["StoredProcedures:GetCBMailStatus"]}" },
                {"GetBsIdv7", $"select {config["StoredProcedures:GetBsIdv7"]}" },
                {"GetCreditReportv7", $"select {config["StoredProcedures:GetCreditReportv7"]}" },
                {"GetForbiddenDataFromPostrge", $"select {config["StoredProcedures:GetForbiddenDataFromPostrge"]}"},
                {"GetAmpBchFromPostrge", $"select {config["StoredProcedures:GetAmpBchFromPostrge"]}"},
                {"GetAntifraudInfo", $"select {config["StoredProcedures:GetAntifraudInfo"]}"}
            };
        }

        /// <summary>
        /// Словарь справочника
        /// </summary>
        private readonly Dictionary<string, string> Functions;

        /// <summary>
        /// Получить строку комнды по названию функции
        /// </summary>
        /// <param name="name">Название</param>
        /// <returns>Строка команды</returns>
        public string GetCommandTextByName(string name)
        {
            if (Functions.TryGetValue(name, out var result))
                return result;

            throw new Exception($"Процедура {name} не найдена");
        }
    }
}
