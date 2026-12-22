using Noo.Api.Auth.External.Types;

namespace Noo.Api.Auth.External.Services;

public interface IUsernameGenerator
{
    /// <summary>
    /// Derives a free username from what the provider told about the account
    /// </summary>
    Task<string> GenerateAsync(
        ExternalUserProfile profile,
        ExternalAuthProviderType provider
    );
}
