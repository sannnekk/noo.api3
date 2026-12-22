using System.Threading.RateLimiting;

namespace Noo.Api.Core.Security.RateLimiter;

public interface INamedRateLimitPolicy
{
    string PolicyName { get; }

    Func<HttpContext, RateLimitPartition<string>> Partitioner { get; }
}
