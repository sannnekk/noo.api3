using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Platform.Models;

namespace Noo.Api.Platform.Services;

public interface IPlatformSettingsRepository : IRepository<PlatformSettingsModel>
{
    public Task<PlatformSettingsModel?> GetSingletonAsync();

    public Task<PlatformSettingsModel> GetOrCreateSingletonAsync();
}
