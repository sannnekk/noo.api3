using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Works.Models;
using Noo.Api.Works.Types;

namespace Noo.Api.Works.Services;

public interface IWorkRepository : IRepository<WorkModel>
{
    Task<WorkModel?> GetWithTasksAsync(Ulid id);

    Task<int> CountSolvedAsync(Ulid id);

    Task<List<int>> GetScoresAsync(Ulid id);

    Task<IReadOnlyList<TaskSummary>> GetTaskSummariesAsync(Ulid id);

    Task<IEnumerable<WorkRelation>> GetWorkRelationsAsync(Ulid workId);
}
