using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;

namespace AIStoSQLWriter_v2.Patterns.Authentication
{
    /// <summary>
    /// Strategy pattern for authentication
    /// </summary>
    public interface IAuthenticationStrategy
    {
        AuthenticationType GetAuthenticationType();
        string GetToken();
        bool RequiresToken();
    }
}
