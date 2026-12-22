using Noo.Api.Core.Security.Authorization;

namespace Noo.Api.Sessions.Services;

public interface IActiveUserService
{
    Task<int> GetActiveCountAsync(UserRoles? role = null);
    Task SetUserActiveAsync(Ulid userId, UserRoles role);
    Task<bool> IsUserActiveAsync(Ulid userId);
    Task<DateTime?> GetLastActiveByUserAsync(Ulid userId);
    Task<Dictionary<UserRoles, int>> GetActiveCountByRolesAsync();
}
