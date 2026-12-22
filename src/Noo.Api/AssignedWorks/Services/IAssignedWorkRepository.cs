using System.Linq.Expressions;
using Noo.Api.AssignedWorks.DTO;
using Noo.Api.AssignedWorks.Models;
using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Users.Models;
using Noo.Api.Works.Types;

namespace Noo.Api.AssignedWorks.Services;

public interface IAssignedWorkRepository : IRepository<AssignedWorkModel>
{
    /// <summary>
    /// Returns array because there can be multiple AssignedWork's as separate attempts for one WorkAssignment.
    /// </summary>
    Task<List<AssignedWorkModel>> GetByWorkAssignmentAsync(
        Ulid workAssignmentId,
        Ulid userId
    );
    Task<int> GetCurrentAttemptAsync(Ulid workAssignmentId, Ulid userId);

    /// <summary>
    /// Tracked load (for mutation) of the assigned work, restricted to works the given user
    /// participates in as student or mentor.
    /// </summary>
    Task<AssignedWorkModel?> GetAsync(Ulid assignedWorkId, Ulid? userId);
    Task<AssignedWorkModel?> GetWholeAsync(Ulid assignedWorkId);

    /// <summary>
    /// Tracked load (for mutation) of the assigned work together with the three comments
    /// written on it, restricted to works the given user participates in as student or mentor.
    /// </summary>
    Task<AssignedWorkModel?> GetWithCommentsAsync(Ulid assignedWorkId, Ulid? userId);

    /// <summary>
    /// Tracked load (for mutation) of the assigned work together with its answers,
    /// restricted to works the given user participates in as student or mentor.
    /// </summary>
    Task<AssignedWorkModel?> GetWithAnswersAsync(Ulid assignedWorkId, Ulid? userId);

    /// <summary>
    /// Tracked load (for mutation) of the assigned work together with its answers
    /// and the work's tasks. Used by the solve flow to run the automatic check.
    /// </summary>
    Task<AssignedWorkModel?> GetWithAnswersAndTasksAsync(Ulid assignedWorkId);
    Task<int> GetCountAsync(
        Expression<Func<AssignedWorkModel, bool>> predicate,
        DateTime from,
        DateTime to
    );
    Task<List<UserModel>> GetUsersByWorkIdAsync(Ulid workId);
    Task<Dictionary<DateTime, int>> GetByDateRangeAsync(
        Expression<Func<AssignedWorkModel, bool>> predicate,
        DateTime from,
        DateTime to
    );
    Task<Dictionary<DateTime, double?>> GetMonthAverageScoresAsync(
        Ulid studentId,
        WorkType? workType
    );

    /// <summary>
    /// Returns the assigned-work counts (total, not solved, not checked, checked)
    /// for the given user in a single aggregate query. The user is matched as
    /// student, main mentor or helper mentor.
    /// </summary>
    Task<AssignedWorksCounts> GetCountsForUserAsync(Ulid userId);
}
