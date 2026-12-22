using StackExchange.Redis;

namespace Noo.Api.Core.DataAbstraction.Cache;

public interface IRedisConnectionFactory
{
    IConnectionMultiplexer Connect(string connectionString);
}
