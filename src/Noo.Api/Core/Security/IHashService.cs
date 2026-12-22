namespace Noo.Api.Core.Security;

public interface IHashService
{
    string Hash(string input);
    bool Verify(string input, string hash);
    /// <summary>A null hash means the account has no password, so verification fails rather than throws.</summary>
    bool VerifyPassword(string passwordToCheck, string? passwordHash);
}
