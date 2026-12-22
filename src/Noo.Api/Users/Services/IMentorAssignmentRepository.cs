using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Users.Models;

namespace Noo.Api.Users.Services;

public interface IMentorAssignmentRepository : IRepository<MentorAssignmentModel>
{
    Task<MentorAssignmentModel?> GetAsync(
        Ulid studentId,
        Ulid mentorId,
        Ulid? subjectId = null
    );

    Task<MentorAssignmentModel?> GetByStudentAndSubjectAsync(Ulid mentorId, Ulid subjectId);

    Task<UserModel?> GetMentorAsync(Ulid studentId, Ulid subjectId);
}
