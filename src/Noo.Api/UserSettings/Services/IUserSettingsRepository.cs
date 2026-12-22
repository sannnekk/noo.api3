using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.UserSettings.Models;

namespace Noo.Api.UserSettings.Services;

public interface IUserSettingsRepository : IRepository<UserSettingsModel>
{
    Task<UserSettingsModel> GetOrCreateAsync(Ulid userId);
}
