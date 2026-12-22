using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Users.Filters;
using Noo.Api.Users.Models;

namespace Noo.Api.Users.Services;

public interface IMentorService
{
    Task<SearchResult<MentorAssignmentModel>> GetMentorAssignmentsAsync(
        Ulid studentId,
        MentorAssignmentFilter filter
    );

    Task<SearchResult<MentorAssignmentModel>> GetStudentAssignmentsAsync(
        Ulid mntorId,
        MentorAssignmentFilter filter
    );

    Task<Ulid> AssignMentorAsync(Ulid studentId, Ulid mentorId, Ulid subjectId);

    Task UnassignMentorAsync(Ulid assignmentId);
}
