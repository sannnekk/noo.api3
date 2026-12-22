using Noo.Api.Auth.DTO;
using Noo.Api.Users.Models;

namespace Noo.Api.Auth.Services;

public interface IAuthService
{
    Task<AuthTokensResult> LoginAsync(LoginDTO request);

    /// <summary>
    /// Opens a session for a user the caller has already authenticated. Enforces only
    /// the block check that applies to every login path.
    /// </summary>
    Task<AuthTokensResult> IssueSessionAsync(UserModel user);

    Task<RefreshResult> RefreshAsync(string? rawRefreshToken);

    Task RegisterAsync(RegisterDTO request);

    Task RequestPasswordResetAsync(string email);

    Task ConfirmPasswordResetAsync(string token, string newPassword);

    Task ConfirmEmailAsync(string token);

    Task<bool> IsUsernameFreeAsync(string username);
}
