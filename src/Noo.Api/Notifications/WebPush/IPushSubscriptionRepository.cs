using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Notifications.Models;

namespace Noo.Api.Notifications.WebPush;

public interface IPushSubscriptionRepository : IRepository<PushSubscriptionModel>
{
    Task<List<PushSubscriptionModel>> GetForUserAsync(Ulid userId, CancellationToken ct = default);
    Task<PushSubscriptionModel?> GetByEndpointAsync(string endpoint);
    Task DeleteForUserAsync(Ulid userId, Ulid subscriptionId);
    Task DeleteByEndpointForUserAsync(Ulid userId, string endpoint);
}
