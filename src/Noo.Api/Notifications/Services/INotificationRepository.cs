using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Notifications.Filters;
using Noo.Api.Notifications.Models;

namespace Noo.Api.Notifications.Services;

public interface INotificationRepository : IRepository<NotificationModel>
{
    Task<SearchResult<NotificationModel>> GetForUserAsync(Ulid userId, NotificationFilter filter);
    Task MarkAsReadAsync(Ulid userId, Ulid notificationId);
    Task MarkAllAsReadAsync(Ulid userId);
    Task DeleteForUserAsync(Ulid userId, Ulid notificationId);
}

