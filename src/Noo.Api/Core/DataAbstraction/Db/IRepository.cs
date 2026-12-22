using Ardalis.Specification;
using AutoFilterer.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Noo.Api.Core.DataAbstraction.Model;
using SystemTextJsonPatch;

namespace Noo.Api.Core.DataAbstraction.Db;

public interface IRepository<T>
    where T : BaseModel
{
    NooDbContext Context { get; init; }

    Task<T?> GetByIdAsync(Ulid id);

    Task<SearchResult<T>> SearchAsync(
        IPaginationFilter filter,
        IEnumerable<ISpecification<T>>? specifications = default
    );

    Task<SearchResult<T>> GetManyAsync(IPaginationFilter filter);

    Task<bool> ExistsAsync(Ulid id);

    void Add(T entity);

    void Delete(T entity);

    void DeleteById(Ulid id);

    Task UpdateWithJsonPatchAsync<TDto>(
        Ulid id,
        JsonPatchDocument<TDto> updateDto,
        IMapper mapper,
        ModelStateDictionary? modelState
    )
        where TDto : class;
}
