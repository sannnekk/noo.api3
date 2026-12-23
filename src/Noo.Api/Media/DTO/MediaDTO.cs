using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Media.Types;

namespace Noo.Api.Media.DTO;

public record MediaDTO : IHasPresignedMedia
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "Media";

    public IEnumerable<MediaDTO?> GetMediaForPresigning()
    {
        return [this];
    }

    [Required]
    [JsonPropertyName("id")]
    public Ulid Id { get; init; }

    [Required]
    [JsonPropertyName("path")]
    public string Path { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("actualName")]
    public string ActualName { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("extension")]
    public string Extension { get; init; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; init; }

    [Required]
    [JsonPropertyName("order")]
    public int Order { get; init; }

    [Required]
    [JsonPropertyName("category")]
    public MediaCategory Category { get; init; }

    [Required]
    [JsonPropertyName("status")]
    public MediaStatus Status { get; init; }

    [JsonPropertyName("entityId")]
    public Ulid? EntityId { get; init; }

    [Required]
    [JsonPropertyName("ownerId")]
    public Ulid OwnerId { get; init; }

    [Required]
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; init; }

    [Required]
    [JsonPropertyName("url")]
    // Settable on purpose: MediaUrlPresigner fills it in place after mapping.
    public string Url { get; set; } = string.Empty;
}
