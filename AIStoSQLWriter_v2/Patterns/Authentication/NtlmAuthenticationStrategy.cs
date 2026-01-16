using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;

namespace AIStoSQLWriter_v2.Patterns.Authentication
{
    /// <summary>
    /// NTLM authentication strategy
    /// </summary>
    public class NtlmAuthenticationStrategy : IAuthenticationStrategy
    {
        public AuthenticationType GetAuthenticationType() => AuthenticationType.NTLM;
        public string GetToken() => string.Empty;
        public bool RequiresToken() => false;
    }
}
