using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Core.Validation.Attributes;
using Noo.Api.Works.Types;

namespace Noo.Api.Works.DTO;

public record CreateWorkTaskDTO
{
    [Required]
    [JsonPropertyName("type")]
    public WorkTaskType Type { get; init; }

    [Required]
    [Range(0, int.MaxValue)]
    [JsonPropertyName("order")]
    public int Order { get; init; }

    // Bounded by the column, not by int: work_task.max_score is TINYINT UNSIGNED, so anything
    // above 255 is a MySQL overflow at save time that the InMemory provider in tests never sees.
    [Required]
    [Range(1, 255)]
    [JsonPropertyName("maxScore")]
    public int MaxScore { get; init; }

    [Required]
    [RichText(AllowEmpty = false)]
    [JsonPropertyName("content")]
    public IRichTextType Content { get; init; } = default!;

    [JsonPropertyName("rightAnswers")]
    public IEnumerable<string>? RightAnswers { get; init; }

    [RichText(AllowEmpty = true, AllowNull = true)]
    [JsonPropertyName("solveHint")]
    public IRichTextType? SolveHint { get; init; }

    [RichText(AllowEmpty = true, AllowNull = true)]
    [JsonPropertyName("explanation")]
    public IRichTextType? Explanation { get; init; }

    [JsonPropertyName("checkStrategy")]
    public WorkTaskCheckStrategy CheckStrategy { get; init; } = WorkTaskCheckStrategy.Manual;

    [JsonPropertyName("showAnswerBeforeCheck")]
    public bool ShowAnswerBeforeCheck { get; init; }

    [JsonPropertyName("checkOneByOne")]
    public bool CheckOneByOne { get; init; }
}
