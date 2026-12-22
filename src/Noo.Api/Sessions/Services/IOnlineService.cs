using Noo.Api.Core.Security.Authorization;
using Noo.Api.Sessions.DTO;

namespace Noo.Api.Sessions.Services;

public interface IOnlineService
{
    Task<int> GetOnlineCountAsync(UserRoles? role = null);
    Task<Dictionary<UserRoles, int>> GetOnlineCountByRolesAsync();
    Task<DateTime?> GetLastOnlineBySessionAsync(Ulid sessionId);
    Task<DateTime?> GetLastOnlineByUserAsync(Ulid userId);
    Task SetSessionOnlineAsync(Ulid sessionId);
    Task SetUserOnlineAsync(Ulid userId, UserRoles role);
    Task<bool> IsUserOnlineAsync(Ulid userId);
    Task<OnlineInfoDTO> GetOnlineInfoAsync(Ulid userId);
}
