using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Cysharp.Serialization.Json;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Works.Types;

namespace Noo.Api.Works.DTO;

public record WorkTaskDTO
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "WorkTask";

    [Required]
    [JsonPropertyName("id")]
    [JsonConverter(typeof(UlidJsonConverter))]
    public Ulid? Id { get; init; }

    [Required]
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; init; }

    [Required]
    [JsonPropertyName("type")]
    public WorkTaskType Type { get; init; }

    [Required]
    [JsonPropertyName("order")]
    public int Order { get; init; }

    [Required]
    [JsonPropertyName("maxScore")]
    public int MaxScore { get; init; }

    [JsonPropertyName("averageScore")]
    public double? AverageScore { get; init; }

    [Required]
    [JsonPropertyName("content")]
    public IRichTextType Content { get; init; } = default!;

    [JsonPropertyName("rightAnswers")]
    public IEnumerable<string>? RightAnswers { get; init; }

    [JsonPropertyName("solveHint")]
    public IRichTextType? SolveHint { get; init; }

    [JsonPropertyName("explanation")]
    public IRichTextType? Explanation { get; init; }

    [Required]
    [JsonPropertyName("checkStrategy")]
    public WorkTaskCheckStrategy CheckStrategy { get; init; } = WorkTaskCheckStrategy.Manual;

    [JsonPropertyName("showAnswerBeforeCheck")]
    public bool ShowAnswerBeforeCheck { get; init; }

    [JsonPropertyName("checkOneByOne")]
    public bool CheckOneByOne { get; init; }
}
