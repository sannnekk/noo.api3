using Noo.Api.Auth.External.Types;

namespace Noo.Api.Auth.External.Providers;

/// <summary>
/// One external identity provider
/// </summary>
/// <remarks>
/// Register an implementation with
/// <c>[RegisterScoped(typeof(IExternalAuthProvider))]</c> and it is discovered automatically,
/// no changing the existing files needed
/// </remarks>
public interface IExternalAuthProvider
{
    ExternalAuthProviderType Type { get; }

    string DisplayName { get; }

    /// <summary>
    /// False when the provider has no credentials configured in this environment
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Whether an email this provider reports is good enough to auto-link an account
    /// </summary>
    bool EmailIsTrusted { get; }

    string BuildAuthorizationUrl(ExternalAuthChallenge challenge, string codeChallenge);

    /// <summary>
    /// Exchanges the callback for a profile
    /// </summary>
    Task<ExternalUserProfile> ResolveProfileAsync(
        ExternalAuthCallback callback,
        ExternalAuthChallenge challenge,
        CancellationToken ct = default
    );
}
