using System.Data;

namespace Domain_lib.Postgre;

/// <summary>
/// Функция посгре
/// </summary>
/// <param name="paramName"></param>
/// <param name="value"></param>
public class PostgresFunction
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="connectionString">Строка подключения</param>
    /// <param name="postgreFunction">Функция посгре</param>
    /// <param name="timeout">Таймаут Nullable</param>
    private PostgresFunction(string connectionString, string postgreFunction, int? timeout = null)
    {
        FunctionName = postgreFunction;
        ConnectionString = connectionString;
        CommandTimeout = timeout;
    }

    /// <summary>
    /// Создать функцию postgres
    /// </summary>
    /// <param name="connectionString">Строка подключения</param>
    /// <param name="postgreFunction">Функция посгре</param>
    /// <param name="timeout">Таймаут Nullable</param>
    /// <returns>Функция посгре</returns>
    public static PostgresFunction Create(string connectionString, string postgreFunction, int? timeout = null)
    {
        return new(connectionString, postgreFunction, timeout);
    }

    /// <summary>
    /// Список параметров
    /// </summary>
    public Dictionary<string, string?> Parameters { get; private set; } = [];

    /// <summary>
    /// Явные типы параметров (имя -> DbType). Заполняется только перегрузкой AddParam с типом.
    /// Если для параметра типа нет — поведение прежнее (полагаемся на DeriveParameters).
    /// </summary>
    public Dictionary<string, DbType> ParameterTypes { get; private set; } = [];

    /// <summary>
    /// Имя функции
    /// </summary>
    public string FunctionName { get; private set; }

    /// <summary>
    /// Строка подключения
    /// </summary>
    public string ConnectionString { get; private set; }

    /// <summary>
    /// Таймаут выполнения команды
    /// </summary>
    public int? CommandTimeout { get; private set; }

    /// <summary>
    /// Установить значение
    /// </summary>
    /// <param name="parameter">Параметр функции, тип определяется через DeriveParameters</param>
    /// <param name="value">Значение</param>
    public PostgresFunction AddParam(string paramName, string? value)
    {
        Parameters.Add(paramName, value);
        return this;
    }
    
    /// <summary>
    /// Добавить параметр с явным указанием типа в БД.
    /// </summary>
    public PostgresFunction AddParam(string paramName, string? value, DbType dbType)
    {
        Parameters.Add(paramName, value);
        ParameterTypes.Add(paramName, dbType);
        return this;
    }
}