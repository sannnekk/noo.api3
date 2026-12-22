using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Platform.DTO;
using Noo.Api.Platform.Models;
using SystemTextJsonPatch;

namespace Noo.Api.Platform.Services;

public interface IPlatformService
{
    string GetPlatformVersion();

    SearchResult<ChangeLogDTO> GetChangelog();

    /// <summary>
    /// Never null: with no row saved, returns the default one
    /// </summary>
    Task<PlatformSettingsModel> GetSettingsAsync();

    Task UpdateSettingsAsync(JsonPatchDocument<UpdatePlatformSettingsDTO> dto);
}
