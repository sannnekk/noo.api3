using Noo.Api.Auth.Models;

namespace Noo.Api.Auth.Services;

public interface ITokenService
{
    (string, DateTime) GenerateAccessToken(AccessTokenPayload payload);

    TokenModel CreateToken(Ulid userId, TokenType type, string? payload = null);

    /// <summary>
    /// Validates the token
    /// </summary>
    /// <returns>
    /// (UserId?, TokenType?, TokenPayload?)
    /// </returns>
    Task<(Ulid?, TokenType?, string?)> ValidateTokenAsync(string token);

    void DeleteTokens(Ulid id, TokenType tokenType);
}
