using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.MediaDownloads.DTO;
using Noo.Api.MediaDownloads.Filters;

namespace Noo.Api.MediaDownloads.Services;

public interface IMediaDownloadService
{
    /// <summary>
    /// Records one download
    /// </summary>
    void Record(Ulid mediaId, Ulid userId, Ulid? courseMaterialId);

    /// <summary>
    /// Download totals for every file attached to a material, files nobody downloaded included
    /// </summary>
    Task<IEnumerable<MaterialFileDownloadSummaryDTO>> GetMaterialSummaryAsync(
        Ulid materialId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Who downloaded the material's files, how often, and when they last did
    /// </summary>
    Task<SearchResult<MaterialFileDownloaderDTO>> GetMaterialDownloadersAsync(
        Ulid materialId,
        MaterialFileDownloadsFilter filter,
        CancellationToken cancellationToken = default
    );
}
