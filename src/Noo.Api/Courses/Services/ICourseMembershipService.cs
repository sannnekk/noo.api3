using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Courses.DTO;
using Noo.Api.Courses.Filters;
using Noo.Api.Courses.Models;

namespace Noo.Api.Courses.Services;

public interface ICourseMembershipService
{
    Task<CourseMembershipModel?> GetMembershipAsync(Ulid courseId, Ulid userId);
    Task<CourseMembershipModel?> GetMembershipByIdAsync(Ulid membershipId);
    Task<SearchResult<CourseMembershipModel>> GetMembershipsAsync(
        CourseMembershipFilter filter,
        Ulid? userId = null
    );
    Task<Ulid> CreateMembershipAsync(CreateCourseMembershipDTO dto);
    Task SoftDeleteMembershipAsync(Ulid membershipId);
}
