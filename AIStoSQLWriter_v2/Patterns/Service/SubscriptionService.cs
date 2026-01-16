using AVEVA.IntegrationService.DataAPI.SDK;
using AVEVA.IntegrationService.DataAPI.SDK.ApiClient;
using AVEVA.IntegrationService.DataAPI.SDK.Event;
using AIStoSQLWriter_v2.Configuration;
using AIStoSQLWriter_v2.Patterns.Authentication;
using AIStoSQLWriter_v2.Patterns.Observer;

namespace AIStoSQLWriter_v2.Patterns.Service
{
    /// <summary>
    /// Service implementation for subscription management
    /// </summary>
    public class SubscriptionService : ISubscriptionService, IDisposable
    {
        private SignalRPubSubClient? _pubSubClient;
        private readonly IAuthenticationStrategy _authStrategy;
        private readonly ILogger _logger;
        private bool _isSubscribed;

        public bool IsSubscribed => _isSubscribed;

        public event EventHandler<PubSubMessageEventArgs>? MessagePublished;

        public SubscriptionService(IAuthenticationStrategy authStrategy, ILogger logger)
        {
            _authStrategy = authStrategy ?? throw new ArgumentNullException(nameof(authStrategy));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<bool> SubscribeAsync(string dataSource)
        {
            try
            {
                var config = AppConfiguration.Instance;
                var host = config.DataApiUrl.TrimEnd('/') + "/";

                if (_pubSubClient == null)
                {
                    var token = _authStrategy.RequiresToken() ? _authStrategy.GetToken() : string.Empty;
                    _pubSubClient = await SignalRHubConnectionFactory.CreatePubSubClient(
                        null,
                        new HubConnectionManager(),
                        _authStrategy.GetAuthenticationType(),
                        host,
                        token: token);

                    _logger.LogInfo("PubSub client created");
                }

                // Unsubscribe first if already subscribed
                if (_isSubscribed)
                {
                    await UnsubscribeAsync(dataSource);
                }

                await _pubSubClient.Subscribe(dataSource);
                _pubSubClient.MessagePublished += OnMessagePublished;
                _isSubscribed = true;

                _logger.LogInfo($"PubSub client subscribed to '{dataSource}'");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error subscribing to '{dataSource}'", ex);
                return false;
            }
        }

        public async Task<bool> UnsubscribeAsync(string dataSource)
        {
            try
            {
                if (_pubSubClient != null && _isSubscribed)
                {
                    _pubSubClient.MessagePublished -= OnMessagePublished;
                    await _pubSubClient.Unsubscribe(dataSource);
                    _isSubscribed = false;
                    _logger.LogInfo($"PubSub client unsubscribed from '{dataSource}'");
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error unsubscribing from '{dataSource}'", ex);
                return false;
            }
        }

        private void OnMessagePublished(object? sender, PubSubMessageEventArgs e)
        {
            MessagePublished?.Invoke(sender, e);
        }

        public void Dispose()
        {
            if (_pubSubClient != null && _isSubscribed)
            {
                _pubSubClient.MessagePublished -= OnMessagePublished;
            }
            _pubSubClient?.Dispose();
        }
    }
}
