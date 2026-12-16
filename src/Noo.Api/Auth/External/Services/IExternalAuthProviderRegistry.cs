using Noo.Api.Auth.External.Providers;
using Noo.Api.Auth.External.Types;

namespace Noo.Api.Auth.External.Services;

public interface IExternalAuthProviderRegistry
{
    /// <summary>
    /// Gets a provider
    /// </summary>
    /// <exception>UnknownExternalAuthProviderException</exception>
    public IExternalAuthProvider Get(ExternalAuthProviderType type);

    public IEnumerable<IExternalAuthProvider> Enabled { get; }
}
