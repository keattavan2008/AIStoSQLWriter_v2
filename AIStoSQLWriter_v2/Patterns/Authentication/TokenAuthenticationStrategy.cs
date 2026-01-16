using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;

namespace AIStoSQLWriter_v2.Patterns.Authentication
{
    /// <summary>
    /// Token-based authentication strategy
    /// </summary>
    public class TokenAuthenticationStrategy : IAuthenticationStrategy
    {
        private readonly string _token;

        public TokenAuthenticationStrategy(string token)
        {
            _token = token ?? throw new ArgumentNullException(nameof(token));
        }

        public AuthenticationType GetAuthenticationType() => AuthenticationType.Connect;
        public string GetToken() => _token;
        public bool RequiresToken() => true;
    }
}
