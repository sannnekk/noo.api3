using Noo.Api.Core.DataAbstraction.Db;
using Noo.Api.Support.DTO;
using Noo.Api.Support.Filters;
using Noo.Api.Support.Models;
using SystemTextJsonPatch;

namespace Noo.Api.Support.Services;

public interface ISupportFaqService
{
    Ulid CreateItem(CreateSupportFaqItemDTO dto);
    Task UpdateItemAsync(Ulid itemId, JsonPatchDocument<UpdateSupportFaqItemDTO> dto);
    void DeleteItem(Ulid itemId);
    Task<SearchResult<SupportFaqItemModel>> GetItemsAsync(SupportFaqItemFilter filter);
}
