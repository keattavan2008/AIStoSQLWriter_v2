using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;
using AIStoSQLWriter_v2.Patterns.Authentication;

namespace AIStoSQLWriter_v2.Patterns.Factory
{
    /// <summary>
    /// Factory pattern for creating API clients
    /// </summary>
    public interface IApiClientFactory
    {
        DataApiClient CreateDataApiClient(IAuthenticationStrategy authStrategy);
        HealthCheckClient CreateHealthCheckClient(IAuthenticationStrategy authStrategy);
    }
}
