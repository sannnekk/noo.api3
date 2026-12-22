using Microsoft.AspNetCore.Authorization;

namespace Noo.Api.Core.Security.Authorization;

public interface IPolicyRegistrar
{
    void RegisterPolicies(AuthorizationOptions options);
}
