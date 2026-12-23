using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Core.Validation.Attributes;

namespace Noo.Api.Snippets.DTO;

public record UpdateSnippetDTO
{
    [JsonPropertyName("name")]
    [StringLength(63)]
    public string? Name { get; init; }

    [JsonPropertyName("content")]
    [RichText(AllowEmpty = false, AllowNull = true)]
    public IRichTextType? Content { get; init; }
}
