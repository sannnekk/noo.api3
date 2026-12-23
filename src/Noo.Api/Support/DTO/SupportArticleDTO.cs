using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Core.Validation.Attributes;
using Noo.Api.Support.Types;

namespace Noo.Api.Support.DTO;

public record SupportArticleDTO
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "SupportArticle";

    [Required]
    [JsonPropertyName("slug")]
    public string Slug { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("order")]
    [Range(0, 255)]
    public int Order { get; init; }

    [Required]
    [JsonPropertyName("id")]
    public Ulid Id { get; init; }

    [Required]
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("content")]
    [RichText(AllowEmpty = false, AllowNull = false)]
    public IRichTextType Content { get; init; } = default!;

    [Required]
    [JsonPropertyName("isActive")]
    public bool IsActive { get; init; } = true;

    [Required]
    [JsonPropertyName("category")]
    public SupportCategory Category { get; init; }

    [Required]
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; init; }
}
