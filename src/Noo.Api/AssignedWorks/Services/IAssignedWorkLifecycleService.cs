using Noo.Api.AssignedWorks.DTO;

namespace Noo.Api.AssignedWorks.Services;

/// <summary>
/// The moves a work makes through solving and checking, and the deadlines those moves
/// are measured against.
/// </summary>
public interface IAssignedWorkLifecycleService
{
    Task MarkAsSolvedAsync(Ulid assignedWorkId);
    Task MarkAsCheckedAsync(Ulid assignedWorkId);
    Task ReturnToSolveAsync(Ulid assignedWorkId);
    Task ReturnToCheckAsync(Ulid assignedWorkId);
    Task ShiftDeadlineAsync(
        Ulid assignedWorkId,
        ShiftAssignedWorkDeadlineOptionsDTO options
    );
}
