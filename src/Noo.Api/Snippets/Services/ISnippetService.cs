using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Snippets.DTO;
using Noo.Api.Snippets.Models;
using SystemTextJsonPatch;

namespace Noo.Api.Snippets.Services;

public interface ISnippetService
{
    void CreateSnippet(Ulid userId, CreateSnippetDTO createSnippetDto);
    Task UpdateSnippetAsync(
        Ulid userId,
        Ulid snippetId,
        JsonPatchDocument<UpdateSnippetDTO> updateSnippetDto
    );
    Task DeleteSnippetAsync(Ulid userId, Ulid snippetId);
    Task<SearchResult<SnippetModel>> GetSnippetsAsync(Ulid userId);
}
