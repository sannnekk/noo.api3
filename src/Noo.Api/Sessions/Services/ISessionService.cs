using Noo.Api.Sessions.Models;

namespace Noo.Api.Sessions.Services;

public interface ISessionService
{
    Task<IEnumerable<SessionModel>> GetSessionsAsync(Ulid userId);
    Task<Ulid> CreateSessionIfNotExistsAsync(HttpContext context, Ulid userId);
    Task<bool> SessionExistsAsync(Ulid sessionId, Ulid userId);
    Task DeleteAllSessionsAsync(Ulid userId);
    Task DeleteSessionAsync(Ulid sessionId, Ulid userId);
    Task DeleteCurrentSessionAsync(Ulid sessionId, Ulid userId);
    Task DeleteSessionByIdAsync(Ulid sessionId);
}
