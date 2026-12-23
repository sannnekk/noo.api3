using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.NooTube.Types;

namespace Noo.Api.NooTube.DTO;

public record UpdateNooTubeVideoDTO
{
    [JsonPropertyName("title")]
    [MinLength(1)]
    [MaxLength(255)]
    public string? Title { get; init; }

    [JsonPropertyName("description")]
    [MaxLength(512)]
    public string? Description { get; init; }

    [JsonPropertyName("thumbnailId")]
    public Ulid? ThumbnailId { get; init; }

    [JsonPropertyName("externalIdentifier")]
    [MaxLength(255)]
    public string? ExternalIdentifier { get; init; }

    [JsonPropertyName("externalUrl")]
    [MaxLength(512)]
    public string? ExternalUrl { get; init; }

    [JsonPropertyName("externalThumbnailUrl")]
    [MaxLength(512)]
    public string? ExternalThumbnailUrl { get; init; }

    [JsonPropertyName("serviceType")]
    public NooTubeServiceType? ServiceType { get; init; }

    [JsonPropertyName("state")]
    public VideoState? State { get; init; }

    [JsonPropertyName("duration")]
    [Range(0, 16_777_215)]
    public int? Duration { get; init; }

    [JsonPropertyName("isActive")]
    public bool? IsActive { get; init; }

    [JsonPropertyName("isListed")]
    public bool? IsListed { get; init; }

    [JsonPropertyName("publishedAt")]
    public DateTime? PublishedAt { get; init; }
}
