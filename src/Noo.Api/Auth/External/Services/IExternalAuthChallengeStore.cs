using Noo.Api.Auth.External.Types;

namespace Noo.Api.Auth.External.Services;

public interface IExternalAuthChallengeStore
{
    Task SaveAsync(ExternalAuthChallenge challenge);

    /// <summary>
    /// Reads the challenge and drops it.
    /// A state is redeemable exactly once,
    /// so a replayed callback cannot reuse the PKCE verifier
    /// </summary>
    Task<ExternalAuthChallenge?> RedeemAsync(string state);
}
