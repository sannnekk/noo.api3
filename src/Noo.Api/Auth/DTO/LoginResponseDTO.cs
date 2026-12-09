using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Security.Authorization;

namespace Noo.Api.Auth.DTO;

public record LoginResponseDTO
{
    [Required]
    [JsonPropertyName("accessToken")]
    public string AccessToken { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("expiresAt")]
    public DateTime ExpiresAt { get; init; }

    [Required]
    [JsonPropertyName("userId")]
    public Ulid UserId { get; init; }

    [Required]
    [JsonPropertyName("userRole")]
    public UserRoles UserRole { get; init; }
}
