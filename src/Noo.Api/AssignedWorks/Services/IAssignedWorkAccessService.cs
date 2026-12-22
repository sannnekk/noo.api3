using Noo.Api.AssignedWorks.Models;

namespace Noo.Api.AssignedWorks.Services;

/// <summary>
/// Who may do what to a work that has already been loaded. The role gate lives in
/// <see cref="AssignedWorkPolicies"/> and runs first; this decides the part that depends on
/// the work itself — whether the caller takes part in it, and what state it is in.
/// </summary>
public interface IAssignedWorkAccessService
{
    bool CanRead(AssignedWorkModel assignedWork);
    bool CanDelete(AssignedWorkModel assignedWork);
    bool CanArchive(AssignedWorkModel assignedWork);
    bool CanAssignMainMentor(AssignedWorkModel assignedWork);
    bool CanAssignHelperMentor(AssignedWorkModel assignedWork);
}
