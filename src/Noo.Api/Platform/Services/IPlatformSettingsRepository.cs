using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Platform.Models;

namespace Noo.Api.Platform.Services;

public interface IPlatformSettingsRepository : IRepository<PlatformSettingsModel>
{
    Task<PlatformSettingsModel?> GetSingletonAsync();

    Task<PlatformSettingsModel> GetOrCreateSingletonAsync();
}
