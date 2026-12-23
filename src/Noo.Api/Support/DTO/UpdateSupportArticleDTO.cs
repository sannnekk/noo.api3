using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Core.Validation.Attributes;
using Noo.Api.Support.Types;

namespace Noo.Api.Support.DTO;

public record UpdateSupportArticleDTO
{
    [JsonPropertyName("title")]
    [MaxLength(255)]
    public string? Title { get; init; }

    [JsonPropertyName("order")]
    [Range(0, 255)]
    public int? Order { get; init; }

    [JsonPropertyName("content")]
    [RichText(AllowEmpty = false, AllowNull = true)]
    public IRichTextType? Content { get; init; }

    [JsonPropertyName("isActive")]
    public bool? IsActive { get; init; } = true;

    [JsonPropertyName("category")]
    public SupportCategory? Category { get; init; }
}
