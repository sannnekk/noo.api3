using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Core.Validation.Attributes;
using Noo.Api.Works.Types;

namespace Noo.Api.Works.DTO;

public record UpdateWorkTaskDTO
{
    [JsonPropertyName("id")]
    public Ulid? Id { get; init; }

    [JsonPropertyName("type")]
    public WorkTaskType? Type { get; init; }

    [Range(0, int.MaxValue)]
    [JsonPropertyName("order")]
    public int? Order { get; init; }

    [Range(1, 255)]
    [JsonPropertyName("maxScore")]
    public int? MaxScore { get; init; }

    [RichText(AllowEmpty = false, AllowNull = true)]
    [JsonPropertyName("content")]
    public IRichTextType? Content { get; init; }

    [JsonPropertyName("rightAnswers")]
    public IEnumerable<string>? RightAnswers { get; init; }

    [RichText(AllowEmpty = true, AllowNull = true)]
    [JsonPropertyName("solveHint")]
    public IRichTextType? SolveHint { get; init; }

    [RichText(AllowEmpty = true, AllowNull = true)]
    [JsonPropertyName("explanation")]
    public IRichTextType? Explanation { get; init; }

    [JsonPropertyName("checkStrategy")]
    public WorkTaskCheckStrategy? CheckStrategy { get; init; }

    [JsonPropertyName("showAnswerBeforeCheck")]
    public bool? ShowAnswerBeforeCheck { get; init; }

    [JsonPropertyName("checkOneByOne")]
    public bool? CheckOneByOne { get; init; }
}
