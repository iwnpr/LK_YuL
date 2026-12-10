using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace credit_data.Health
{
    public class BasicHealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var isHealthy = true;

            if (isHealthy)
            {
                return Task.FromResult(
                    HealthCheckResult.Healthy("Сервис запущен."));
            }

            return Task.FromResult(
                  new HealthCheckResult(
                      context.Registration.FailureStatus,
                      "Сервис недоступен."));
        }
    }



}
