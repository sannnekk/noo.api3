using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Support.DTO;
using Noo.Api.Support.Filters;
using Noo.Api.Support.Models;
using SystemTextJsonPatch;

namespace Noo.Api.Support.Services;

public interface ISupportService
{
    Ulid CreateArticle(CreateSupportArticleDTO dto);
    Task UpdateArticleAsync(Ulid articleId, JsonPatchDocument<UpdateSupportArticleDTO> dto);
    void DeleteArticle(Ulid articleId);
    Task<SupportArticleModel?> GetArticleAsync(string articleSlug);
    Task<SearchResult<SupportArticleModel>> GetArticlesAsync(SupportArticleFilter filter);
}
