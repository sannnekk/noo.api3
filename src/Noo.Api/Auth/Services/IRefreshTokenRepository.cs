using Noo.Api.Auth.Models;
using Noo.Api.Core.DataAbstraction.Db;

namespace Noo.Api.Auth.Services;

public interface IRefreshTokenRepository : IRepository<RefreshTokenModel>
{
    Task<RefreshTokenModel?> GetByHashAsync(string tokenHash);
    void DeleteForSession(Ulid sessionId);
}
