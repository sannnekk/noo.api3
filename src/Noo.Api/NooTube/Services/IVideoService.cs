using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.NooTube.DTO;
using Noo.Api.NooTube.Engines;
using Noo.Api.NooTube.Filters;
using Noo.Api.NooTube.Models;
using Noo.Api.NooTube.Types;
using SystemTextJsonPatch;

namespace Noo.Api.NooTube.Services;

public interface IVideoService
{
    Task<SearchResult<NooTubeVideoModel>> GetAsync(VideoFilter filter);

    Task<NooTubeVideoModel?> GetByIdAsync(Ulid videoId);

    Task<VideoStatistics> GetStatisticsAsync(Ulid videoId, DateTime? from, DateTime? to);

    Task<NooTubeVideoUploadDTO> CreateAsync(CreateNooTubeVideoDTO createDto);

    Task FinishUploadAsync(Ulid videoId);

    Task UpdateEngineStatusAsync(
        NooTubeServiceType serviceType,
        string externalId,
        string? rawStatus
    );

    Task UpdateAsync(Ulid videoId, JsonPatchDocument<UpdateNooTubeVideoDTO> patch);

    Task ToggleFavouriteAsync(Ulid videoId);

    Task DeleteAsync(Ulid videoId);

    Task ToggleReactionAsync(Ulid videoId, VideoReaction reaction);

    Task<NooTubeVideoReactionsDTO> GetReactionsAsync(Ulid videoId);
}
