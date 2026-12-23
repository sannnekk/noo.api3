using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.NooTube.Types;

namespace Noo.Api.NooTube.DTO;

public record CreateNooTubeVideoDTO
{
    [JsonPropertyName("title")]
    [Required]
    [MinLength(1)]
    [MaxLength(255)]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("serviceType")]
    public NooTubeServiceType ServiceType { get; init; } = NooTubeServiceType.Kinescope;

    [JsonPropertyName("description")]
    [MaxLength(512)]
    public string? Description { get; init; }

    [JsonPropertyName("thumbnailId")]
    public Ulid? ThumbnailId { get; init; }

    [JsonPropertyName("fileSize")]
    [Required]
    [Range(1, long.MaxValue)]
    public long FileSize { get; init; }

    [JsonPropertyName("fileName")]
    [MaxLength(255)]
    public string? FileName { get; init; }

    [Required]
    [JsonPropertyName("isActive")]
    public bool IsActive { get; init; } = false;

    [Required]
    [JsonPropertyName("isListed")]
    public bool IsListed { get; init; } = false;

    [JsonPropertyName("publishedAt")]
    public DateTime? PublishedAt { get; init; }
}
