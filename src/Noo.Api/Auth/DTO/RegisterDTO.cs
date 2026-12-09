using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Validation.Attributes;

namespace Noo.Api.Auth.DTO;

public record RegisterDTO
{
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    [JsonPropertyName("username")]
    public string Username { get; init; } = string.Empty;

    [Required]
    [Password]
    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;
}
