namespace Noo.Api.Core.DataAbstraction.Cache;

public interface ICacheRepository
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
    Task RemoveAsync(string key);
    Task<int> CountAsync(string pattern = "*");
}
