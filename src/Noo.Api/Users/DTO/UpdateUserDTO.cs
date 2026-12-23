using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.Users.DTO;

public record UpdateUserDTO
{
    [JsonPropertyName("username")]
    [MinLength(1)]
    [MaxLength(63)]
    public string? Username { get; init; }

    [JsonPropertyName("email")]
    [EmailAddress]
    public string? Email { get; init; }

    [JsonPropertyName("phone")]
    [MinLength(1)]
    [MaxLength(30)]
    public string? Phone { get; init; }

    [JsonPropertyName("name")]
    [MinLength(1)]
    [MaxLength(255)]
    public string? Name { get; init; }

    [JsonPropertyName("telegramId")]
    [MinLength(1)]
    [MaxLength(63)]
    public string? TelegramId { get; init; }

    [JsonPropertyName("telegramUsername")]
    [MinLength(1)]
    [MaxLength(255)]
    public string? TelegramUsername { get; init; }
}
