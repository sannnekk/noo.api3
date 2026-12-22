using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Notifications.DTO;
using Noo.Api.Notifications.Filters;
using Noo.Api.Notifications.Models;

namespace Noo.Api.Notifications.Services;

public interface INotificationService
{
    Task CreateNotificationAsync(CreateNotificationDTO options);
    Task BulkCreateNotificationsAsync(BulkCreateNotificationsDTO options);
    Task DeleteNotificationAsync(Ulid notificationId, Ulid userId);
    Task<SearchResult<NotificationModel>> GetNotificationsAsync(Ulid userId, NotificationFilter filter);
    Task MarkAsReadAsync(Ulid userId, Ulid notificationId);
    Task MarkAllAsReadAsync(Ulid userId);
}
