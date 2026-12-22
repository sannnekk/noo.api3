using Noo.Api.Auth.External.Providers;
using Noo.Api.Auth.External.Types;

namespace Noo.Api.Auth.External.Services;

public interface IExternalAuthProviderRegistry
{
    /// <summary>
    /// Gets a provider
    /// </summary>
    /// <exception>UnknownExternalAuthProviderException</exception>
    IExternalAuthProvider Get(ExternalAuthProviderType type);

    IEnumerable<IExternalAuthProvider> Enabled { get; }
}
