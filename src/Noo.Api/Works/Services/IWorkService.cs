using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Works.DTO;
using Noo.Api.Works.Filters;
using Noo.Api.Works.Models;
using Noo.Api.Works.Types;
using SystemTextJsonPatch;

namespace Noo.Api.Works.Services;

public interface IWorkService
{
    Task<WorkModel?> GetWorkAsync(Ulid id);

    Task<SearchResult<WorkModel>> GetWorksAsync(WorkFilter filter);

    Ulid CreateWork(CreateWorkDTO work);

    Task UpdateWorkAsync(Ulid id, JsonPatchDocument<UpdateWorkDTO> workUpdatePayload);

    void DeleteWork(Ulid id);

    Task<WorkStatistics?> GetWorkStatisticsAsync(Ulid id);

    Task<IEnumerable<WorkRelation>> GetWorkRelationsAsync(Ulid workId);
}
