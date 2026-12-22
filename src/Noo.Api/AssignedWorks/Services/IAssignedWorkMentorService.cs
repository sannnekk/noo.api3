using Noo.Api.AssignedWorks.DTO;

namespace Noo.Api.AssignedWorks.Services;

/// <summary>
/// Who checks a work: the main mentor it is handed to, and the helper who may join them.
/// </summary>
public interface IAssignedWorkMentorService
{
    Task AddHelperMentorAsync(Ulid assignedWorkId, AddHelperMentorOptionsDTO options);
    Task ReplaceMainMentorAsync(Ulid assignedWorkId, ReplaceMainMentorOptionsDTO options);
}
