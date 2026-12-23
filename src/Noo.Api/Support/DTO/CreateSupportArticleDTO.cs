using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Core.Validation.Attributes;
using Noo.Api.Support.Types;

namespace Noo.Api.Support.DTO;

public record CreateSupportArticleDTO
{
    [JsonPropertyName("title")]
    [Required]
    [MaxLength(255)]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("order")]
    [Required]
    [Range(0, 255)]
    public int Order { get; init; }

    [JsonPropertyName("content")]
    [RichText(AllowEmpty = false, AllowNull = false)]
    public IRichTextType Content { get; init; } = default!;

    [JsonPropertyName("isActive")]
    public bool IsActive { get; init; } = true;

    [JsonPropertyName("category")]
    public SupportCategory Category { get; init; }
}
