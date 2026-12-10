using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace credit_data.Health
{
    public class MultiDatabaseHealthCheck(IConfiguration configuration) : IHealthCheck
    {
        private readonly IConfiguration _configuration = configuration;

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var results = new Dictionary<string, object>();
            var connectionStrings = _configuration.GetSection("ConnectionStrings").GetChildren();

            foreach (var cs in connectionStrings)
            {
                try
                {
                    //// Определяем тип БД по префиксу connection string
                    //if (cs.Value.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    // SQL Server
                    //    await using var sqlConn = new SqlConnection(cs.Value);
                    //    await sqlConn.OpenAsync(cancellationToken);
                    //    var sqlCmd = sqlConn.CreateCommand();
                    //    sqlCmd.CommandText = "SELECT 1";
                    //    await sqlCmd.ExecuteScalarAsync(cancellationToken);
                    //    results[cs.Key] = HealthCheckResult.Healthy("SQL Server connection OK");
                    //}
                    if (cs.Value.StartsWith("Server=", StringComparison.OrdinalIgnoreCase))
                    {
                        // PostgreSQL (нужен Npgsql)
                        await using var pgConn = new NpgsqlConnection(cs.Value);
                        await pgConn.OpenAsync(cancellationToken);
                        var pgCmd = new NpgsqlCommand("SELECT 1", pgConn);
                        await pgCmd.ExecuteScalarAsync(cancellationToken);
                        results[cs.Key] = HealthCheckResult.Healthy("PostgreSQL connection OK");
                    }
                    // Добавьте другие типы БД по аналогии
                }
                catch (Exception ex)
                {
                    results[cs.Key] = new HealthCheckResult(context.Registration.FailureStatus, $"Connection '{cs.Key}' failed", ex);
                }
            }

            if (results.Any(x => (x.Value as HealthCheckResult?).Value.Status != HealthStatus.Healthy))
                return HealthCheckResult.Unhealthy("С БД что-то не так", data: results);
            else
                return HealthCheckResult.Healthy("Все коннекты к БД ОК", data: results);
        }
    }
}