using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Subjects.DTO;
using Noo.Api.Subjects.Filters;
using Noo.Api.Subjects.Models;
using SystemTextJsonPatch;

namespace Noo.Api.Subjects.Services;

public interface ISubjectService
{
    Task<SubjectModel?> GetSubjectByIdAsync(Ulid id);

    Task<SearchResult<SubjectModel>> GetSubjectsAsync(SubjectFilter filter);

    Ulid CreateSubject(SubjectCreationDTO subject);

    Task UpdateSubjectAsync(Ulid id, JsonPatchDocument<SubjectUpdateDTO> subject);

    void DeleteSubject(Ulid id);
}
