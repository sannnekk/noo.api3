using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Sessions.Models;
using Noo.Api.Sessions.Types;

namespace Noo.Api.Sessions.Services;

public interface ISessionRepository : IRepository<SessionModel>
{
    void DeleteAllSessions(Ulid userId);
    bool DeleteSession(Ulid sessionId, Ulid userId);
    Task<SessionModel?> GetAsync(Ulid sessionId, Ulid userId);
    Task<bool> ExistsAsync(Ulid sessionId, Ulid userId);
    Task<SessionModel?> GetByDeviceIdAsync(Ulid userId, string deviceId);
    Task<SessionModel?> GetByUserAgentAsync(Ulid userId, string userAgent);
    Task<IEnumerable<SessionModel>> GetManyOfUserAsync(Ulid userId);

    /// <summary>
    /// Counts the distinct users active in the given period per browser. A user active on several
    /// browsers is counted once in each of them.
    /// </summary>
    Task<IReadOnlyList<BrowserUserCount>> GetUserCountByBrowserAsync(
        DateTime from,
        DateTime to
    );

    /// <summary>
    /// Counts the distinct users active in the given period per kind of device. A user active on
    /// several kinds of device is counted once in each of them.
    /// </summary>
    Task<IReadOnlyList<DeviceTypeUserCount>> GetUserCountByDeviceTypeAsync(
        DateTime from,
        DateTime to
    );
}
