using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Support.Models;

namespace Noo.Api.Support.Services;

public interface ISupportArticleRepository : IRepository<SupportArticleModel>
{
    Task<SupportArticleModel?> GetBySlugAsync(string slug);
}
