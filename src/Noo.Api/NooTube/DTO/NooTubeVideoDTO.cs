using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Media.DTO;
using Noo.Api.NooTube.Types;
using Noo.Api.Users.DTO;

namespace Noo.Api.NooTube.DTO;

public record NooTubeVideoDTO : IHasPresignedMedia
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "NooTubeVideo";

    [Required]
    [JsonPropertyName("id")]
    public Ulid Id { get; init; }

    [Required]
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("thumbnailId")]
    public Ulid? ThumbnailId { get; init; }

    [JsonPropertyName("externalIdentifier")]
    public string? ExternalIdentifier { get; init; }

    [JsonPropertyName("externalUrl")]
    public string? ExternalUrl { get; init; }

    [JsonPropertyName("externalThumbnailUrl")]
    public string? ExternalThumbnailUrl { get; init; }

    [Required]
    [JsonPropertyName("serviceType")]
    public NooTubeServiceType ServiceType { get; init; }

    [Required]
    [JsonPropertyName("state")]
    public VideoState State { get; init; } = VideoState.NotUploaded;

    [JsonPropertyName("duration")]
    public int? Duration { get; init; }

    [Required]
    [JsonPropertyName("isActive")]
    public bool IsActive { get; init; }

    [Required]
    [JsonPropertyName("isListed")]
    public bool IsListed { get; init; }

    [Required]
    [JsonPropertyName("isFavourite")]
    public bool IsFavourite { get; init; }

    [Required]
    [JsonPropertyName("publishedAt")]
    public DateTime? PublishedAt { get; init; }

    [Required]
    [JsonPropertyName("uploadedById")]
    public Ulid UploadedById { get; init; }

    [JsonPropertyName("uploadedBy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public UserDTO? UploadedBy { get; init; }

    [JsonPropertyName("thumbnail")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MediaDTO? Thumbnail { get; init; }

    [JsonPropertyName("createdAt")]
    [Required]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; init; }

    public IEnumerable<MediaDTO?> GetMediaForPresigning()
    {
        return PresignedMedia.Collect(Thumbnail, UploadedBy);
    }
}
