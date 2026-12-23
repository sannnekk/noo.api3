using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.NooTube.DTO;

public record UpdateNooTubeVideoCommentDTO
{
    [JsonPropertyName("content")]
    [Required]
    [MinLength(1)]
    [MaxLength(512)]
    public string Content { get; init; } = string.Empty;
}
