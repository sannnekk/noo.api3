using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Courses.Models;

namespace Noo.Api.Courses.Services;

public interface ICourseWorkAssignmentRepository : IRepository<CourseWorkAssignmentModel>
{
    Task<CourseWorkAssignmentModel> GetWithWorkAsync(Ulid workAssignmentId);
}
