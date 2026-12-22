using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.SavedTasks.DTO;
using Noo.Api.SavedTasks.Filters;
using Noo.Api.SavedTasks.Models;

namespace Noo.Api.SavedTasks.Services;

public interface ISavedTaskService
{
    Task<Ulid> CreateSavedTaskAsync(CreateSavedTaskDTO createSavedTaskDTO);
    Task<SearchResult<SavedTaskModel>> GetSavedTasksAsync(SavedTaskFilter filter);
    Task<IEnumerable<SavedTaskReferenceDTO>> GetReferencesAsync(Ulid? assignedWorkId);
    Task DeleteSavedTaskAsync(Ulid savedTaskId);

    /// <summary>
    /// The subjects the current student can run a quiz on, with how many cards
    /// each holds.
    /// </summary>
    Task<IEnumerable<SavedTaskSubjectDTO>> GetSubjectSummariesAsync();

    /// <summary>
    /// A random deck for a quiz. Throws when the subject holds fewer than
    /// <see cref="SavedTaskConfig.MinQuizCardCount"/> cards.
    /// </summary>
    Task<IEnumerable<SavedTaskModel>> GetQuizDeckAsync(Ulid? subjectId, int count);

    /// <summary>
    /// Scores an answer to one saved task with the checker the work it came from
    /// was scored by. Throws when the task is not one that can be checked
    /// automatically.
    /// </summary>
    Task<SavedTaskAnswerCheckDTO> CheckAnswerAsync(
        Ulid savedTaskId,
        CheckSavedTaskAnswerDTO checkAnswerDto
    );
}
