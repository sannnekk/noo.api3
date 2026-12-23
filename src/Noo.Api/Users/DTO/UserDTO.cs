using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Security.Authorization;
using Noo.Api.Media.DTO;

namespace Noo.Api.Users.DTO;

public record UserDTO : IHasPresignedMedia
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "User";

    public IEnumerable<MediaDTO?> GetMediaForPresigning()
    {
        return PresignedMedia.Collect(Avatar);
    }

    [Required]
    [JsonPropertyName("id")]
    public Ulid Id { get; init; }

    [Required]
    [JsonPropertyName("username")]
    public string Username { get; init; } = string.Empty;

    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Email { get; init; }

    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [Required]
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("telegramId")]
    public string? TelegramId { get; init; }

    [JsonPropertyName("telegramUsername")]
    public string? TelegramUsername { get; init; }

    [Required]
    [JsonPropertyName("role")]
    public UserRoles Role { get; init; } = UserRoles.Student;

    [JsonPropertyName("avatar")]
    public UserAvatarDTO? Avatar { get; init; }

    /// <summary>
    /// Mentors of the user, filled where the query loads them (the user
    /// search). Only students have mentors, so it stays empty for everyone else.
    /// </summary>
    [Required]
    [JsonPropertyName("mentors")]
    public IEnumerable<UserMentorDTO> Mentors { get; init; } = [];

    [JsonIgnore]
    public string PasswordHash { get; init; } = string.Empty;

    [JsonPropertyName("isBlocked")]
    public bool IsBlocked { get; init; }

    [JsonPropertyName("isVerified")]
    public bool IsVerified { get; init; }

    [Required]
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; init; }
}
