using Noo.Api.Auth.External.Exceptions;

namespace Noo.Api.Auth.External.Types;

public sealed record ExternalAuthCallback(IReadOnlyDictionary<string, string> Parameters)
{
    public string? Get(string key) => Parameters.TryGetValue(key, out var value) ? value : null;

    public string Require(string key) =>
        Get(key) is { Length: > 0 } value
            ? value
            : throw new ExternalAuthCallbackParameterException(key);
}
