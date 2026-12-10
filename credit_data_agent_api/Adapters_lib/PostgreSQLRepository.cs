using Application_lib;
using Domain_lib.Postgre;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using System.Data;
using System.Globalization;
using System.Xml.Linq;

namespace Adapters_lib
{
    /// <summary>
    /// Сервис для вызова функций из postgresql
    /// </summary>
    /// <param name="configuration">Конфигурация</param>
    /// <param name="logger">Логгер</param>
    public class PostgreSQLRepository : IPostgreSQLRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PostgreSQLRepository> _logger;
        private readonly NpgSqlFunctionsService _functionsReference;

        public PostgreSQLRepository(
            IConfiguration configuration,
            ILogger<PostgreSQLRepository> logger,
            NpgSqlFunctionsService functionsReference)
        {
            _configuration = configuration;
            _logger = logger;
            _functionsReference = functionsReference;
        }
        
        /// <summary>
        /// Получить данные как XDocument
        /// </summary>
        /// <param name="postgresFunction">Функция с параметрами</param>
        /// <returns>XDocument</returns>
        public async Task<XDocument?> GetResultAsXDocument(PostgresFunction postgresFunction)
        {
            try
            {
                string? result = await GetResultAsString(postgresFunction);
                if (!string.IsNullOrEmpty(result))
                    return XDocument.Parse(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Результат функции {function} - ошибка парсинга xml.", postgresFunction.FunctionName);
            }
            return null;
        }

        /// <summary>
        /// получить данные как строку
        /// </summary>
        /// <param name="postgresFunction">Функция с параметрами</param>
        /// <returns>Строка с результатом</returns>
        /// <summary>
        /// Установить значение
        /// </summary>
        /// <param name="parameter">Параметр функции</param>
        /// <param name="value">Значение</param>
        public async Task<string?> GetResultAsString(PostgresFunction postgresFunction)
        {
            using var connection = new NpgsqlConnection(_configuration.GetConnectionString(postgresFunction.ConnectionString));
            try
            {
                await connection.OpenAsync();
                using var command = connection.CreateCommand();
                command.CommandText = _functionsReference.GetCommandTextByName(postgresFunction.FunctionName)
                    + $"({string.Join(',', postgresFunction.Parameters.Keys)});";
                NpgsqlCommandBuilder.DeriveParameters(command);

                _logger.LogDebug("Вызов функции {function} из БД {connectionString}. Параметры {params}. Таймаут команды {CommandTimeout}",
                    postgresFunction.FunctionName,
                    postgresFunction.ConnectionString,
                    string.Join(',', postgresFunction.Parameters),
                    postgresFunction.CommandTimeout
                );

                for (int i = 0; i < command.Parameters.Count; i++)
                {
                    var kvp = postgresFunction.Parameters.ElementAtOrDefault(i);
                    // тип берём из явного словаря, если он задан для этого параметра
                    DbType? explicitType = postgresFunction.ParameterTypes.TryGetValue(kvp.Key, out var t)
                        ? t
                        : null;
                    SetValue(command.Parameters[i], kvp.Value, explicitType);
                }

                if (postgresFunction.CommandTimeout.HasValue)
                    command.CommandTimeout = postgresFunction.CommandTimeout.Value;

                using var reader = await command.ExecuteReaderAsync();
                await reader.ReadAsync();
                var result = reader.GetValue(0).ToString();

                _logger.LogDebug("Результат функции {function}: {result}", postgresFunction.FunctionName, result);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Запрос функции {function} из БД {connectionString} завершился с ошибкой.",
                    postgresFunction.FunctionName, postgresFunction.ConnectionString);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) await connection.CloseAsync();
            }
            return null;
        }

        /// <summary>
        /// Преобразовать значения согласно типу в постгре.
        /// Если explicitType задан — он выставляется явно (убирает ошибку 42P18).
        /// Если нет — прежнее поведение (тип уже выставлен DeriveParameters).
        /// </summary>
        /// <param name="parameter">Параметр функции в БД</param>
        /// <param name="value">Значение</param>
        /// <param name="explicitType">Явный тип параметра (опционально)</param>
        private void SetValue(NpgsqlParameter parameter, string? value, DbType? explicitType = null)
        {
            if (explicitType.HasValue)
                parameter.DbType = explicitType.Value;

            if (string.IsNullOrWhiteSpace(value))
            {
                _logger.LogWarning("Value is empty {ParameterName}", parameter.ParameterName);
                parameter.Value = DBNull.Value;
                return;
            }

            var culture = CultureInfo.InvariantCulture;
            var dbType = explicitType ?? parameter.DbType;

            parameter.Value = dbType switch
            {
                DbType.Int64                   => long.Parse(value, culture),
                DbType.Int32                   => int.Parse(value, culture),
                DbType.Int16                   => short.Parse(value, culture),
                DbType.Decimal                 => decimal.Parse(value, NumberStyles.Any, culture),
                DbType.Double                  => double.Parse(value, culture),
                DbType.Boolean                 => ParseBool(value),
                DbType.Date or DbType.DateTime => ParseDate(value),
                _                              => value,
            };
        }

        private static bool ParseBool(string value)
            => value is "1" or "t" or "true" or "True" || (bool.TryParse(value, out var b) && b);

        private static DateTime ParseDate(string value)
        {
            string[] formats = [
                "yyyy-MM-dd", 
                "dd.MM.yyyy", 
                "yyyy-MM-ddTHH:mm:ss", 
                "dd.MM.yyyy HH:mm:ss"];
            
            return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)
                ? dt
                : DateTime.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}