using Noo.Api.AssignedWorks.DTO;
using Noo.Api.AssignedWorks.Filters;
using Noo.Api.AssignedWorks.Models;
using Noo.Api.Core.DataAbstraction.Db;

namespace Noo.Api.AssignedWorks.Services;

/// <summary>
/// The work as a record: handing one out, reading it, listing it, putting it away.
/// What happens <em>to</em> it while it is being solved and checked lives in
/// <see cref="IAssignedWorkLifecycleService"/>, <see cref="IAssignedWorkEditingService"/>
/// and <see cref="IAssignedWorkMentorService"/>.
/// </summary>
public interface IAssignedWorkService
{
    Task<Ulid> CreateAsync(Ulid workAssignmentId);
    Task<AssignedWorkModel?> GetAsync(Ulid assignedWorkId);
    Task<List<AssignedWorkModel>> GetByWorkAssignmentAsync(Ulid workAssignmentId);
    Task<SearchResult<AssignedWorkModel>> GetAssignedWorksAsync(AssignedWorkFilter filter);
    Task<AssignedWorksMetadataDTO> GetMetadataAsync(Ulid userId);
    Task<Ulid> RemakeAsync(Ulid assignedWorkId, RemakeAssignedWorkOptionsDTO options);
    Task ArchiveAsync(Ulid assignedWorkId);
    Task UnarchiveAsync(Ulid assignedWorkId);
    Task DeleteAsync(Ulid assignedWorkId);
}
