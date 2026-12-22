using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Noo.Api.Core.ThirdPartyServices;

public interface IHealthCheckable
{
    Task<HealthCheckResult> HealthCheckAsync();
}
