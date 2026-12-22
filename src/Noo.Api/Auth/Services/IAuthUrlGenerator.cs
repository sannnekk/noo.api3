using Noo.Api.Auth.External.Types;

namespace Noo.Api.Auth.Services;

public interface IAuthUrlGenerator
{
    string GenerateEmailVerificationUrl(string token);

    string GeneratePasswordResetUrl(string token);

    string GenerateEmailChangeUrl(string token);

    string GenerateExternalAuthCallbackUrl(ExternalAuthProviderType provider);
}
