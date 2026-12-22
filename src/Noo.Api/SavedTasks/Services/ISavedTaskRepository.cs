using Noo.Api.AssignedWorks.Models;
using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.SavedTasks.DTO;
using Noo.Api.SavedTasks.Models;

namespace Noo.Api.SavedTasks.Services;

public interface ISavedTaskRepository : IRepository<SavedTaskModel>
{
    Task<SavedTaskModel?> GetAsync(Ulid userId, Ulid taskId);

    /// <summary>
    /// The user's saved tasks as bare references
    /// </summary>
    Task<IEnumerable<SavedTaskReferenceDTO>> GetReferencesAsync(Ulid userId, Ulid? assignedWorkId);

    /// <summary>
    /// The assigned work a student may save the given task from
    /// </summary>
    Task<AssignedWorkModel?> GetSavableWorkAsync(Ulid studentId, Ulid assignedWorkId, Ulid taskId);

    /// <summary>
    /// The subjects the user has saved tasks on, with how many on each
    /// </summary>
    Task<IEnumerable<SavedTaskSubjectDTO>> GetSubjectSummariesAsync(Ulid userId);

    /// <summary>
    /// How many saved tasks the user has, on one subject or across all of them
    /// </summary>
    Task<int> CountAsync(Ulid userId, Ulid? subjectId);

    /// <summary>
    /// A random handful of the user's saved tasks
    /// </summary>
    Task<IEnumerable<SavedTaskModel>> GetRandomAsync(Ulid userId, Ulid? subjectId, int count);

    Task<SavedTaskModel?> GetWithTaskAsync(Ulid userId, Ulid savedTaskId);
}
