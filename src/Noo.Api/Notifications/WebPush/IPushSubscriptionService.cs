using Noo.Api.Notifications.DTO;
using Noo.Api.Notifications.Models;

namespace Noo.Api.Notifications.WebPush;

public interface IPushSubscriptionService
{
    WebPushPublicKeyDTO GetPublicKey();
    Task<List<PushSubscriptionModel>> GetForUserAsync(Ulid userId);
    Task<Ulid> SubscribeAsync(Ulid userId, CreatePushSubscriptionDTO dto);
    Task UnsubscribeAsync(Ulid userId, string endpoint);
    Task DeleteAsync(Ulid userId, Ulid subscriptionId);
    Task SendToUserAsync(Ulid userId, WebPushPayload payload, bool urgent, CancellationToken ct = default);
}
