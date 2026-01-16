using AVEVA.IntegrationService.DataAPI.SDK;
using AVEVA.IntegrationService.DataAPI.SDK.Event;

namespace AIStoSQLWriter_v2.Patterns.Service
{
    /// <summary>
    /// Service pattern for subscription management
    /// </summary>
    public interface ISubscriptionService
    {
        Task<bool> SubscribeAsync(string dataSource);
        Task<bool> UnsubscribeAsync(string dataSource);
        bool IsSubscribed { get; }
        event EventHandler<PubSubMessageEventArgs>? MessagePublished;
    }
}
