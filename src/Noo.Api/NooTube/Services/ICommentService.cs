using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.NooTube.DTO;
using Noo.Api.NooTube.Filters;
using Noo.Api.NooTube.Models;
using SystemTextJsonPatch;

namespace Noo.Api.NooTube.Services;

public interface ICommentService
{
    Task<SearchResult<NooTubeVideoCommentModel>> GetAsync(CommentFilter filter);

    void CreateComment(Ulid videoId, CreateNooTubeVideoCommentDTO comment);

    Task UpdateAsync(Ulid commentId, JsonPatchDocument<UpdateNooTubeVideoCommentDTO> patch);

    Task DeleteCommentAsync(Ulid commentId);
}
