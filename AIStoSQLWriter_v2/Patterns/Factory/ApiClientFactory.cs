using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;
using AIStoSQLWriter_v2.Configuration;
using AIStoSQLWriter_v2.Patterns.Authentication;

namespace AIStoSQLWriter_v2.Patterns.Factory
{
    /// <summary>
    /// Factory implementation for creating API clients
    /// </summary>
    public class ApiClientFactory : IApiClientFactory
    {
        private readonly AppConfiguration _config;

        public ApiClientFactory()
        {
            _config = AppConfiguration.Instance;
        }

        public DataApiClient CreateDataApiClient(IAuthenticationStrategy authStrategy)
        {
            var host = _config.DataApiUrl.TrimEnd('/') + "/";
            var token = authStrategy.RequiresToken() ? authStrategy.GetToken() : string.Empty;

            return new DataApiClient(
                host: host,
                authType: authStrategy.GetAuthenticationType(),
                waitingTimeInMinutesForLiveData: _config.WaitingTimeInMinutesForLiveData,
                connectToken: token,
                hubCancellationToken: new CancellationTokenSource()
            );
        }

        public HealthCheckClient CreateHealthCheckClient(IAuthenticationStrategy authStrategy)
        {
            var host = _config.DataApiUrl.TrimEnd('/') + "/";
            var token = authStrategy.RequiresToken() ? authStrategy.GetToken() : string.Empty;

            return HealthCheckClientFactory.CreateHealthCheckHttpClient(host, token);
        }
    }
}
