using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.AssignedWorks.Types;
using Noo.Api.Core.Utils.Richtext;
using Noo.Api.Core.Validation.Attributes;

namespace Noo.Api.AssignedWorks.DTO;

public record UpsertAssignedWorkAnswerDTO
{
    [JsonPropertyName("id")]
    public Ulid? Id { get; init; }

    [JsonPropertyName("richTextContent")]
    [RichText(AllowEmpty = true, AllowNull = true)]
    public IRichTextType? RichTextContent { get; init; }

    [JsonPropertyName("wordContent")]
    [MaxLength(63)]
    public string? WordContent { get; init; }

    [JsonPropertyName("mentorComment")]
    [RichText(AllowEmpty = true, AllowNull = true)]
    public IRichTextType? MentorComment { get; init; }

    [JsonPropertyName("score")]
    [Range(0, 500)]
    public int? Score { get; init; }

    [JsonPropertyName("maxScore")]
    [Range(0, 500)]
    public int MaxScore { get; init; }

    [JsonPropertyName("detailedScore")]
    public Dictionary<string, int>? DetailedScore { get; init; }

    [JsonPropertyName("status")]
    [Required]
    public AssignedWorkAnswerStatus Status { get; init; } = AssignedWorkAnswerStatus.NotSubmitted;

    [JsonPropertyName("taskId")]
    [Required]
    public Ulid TaskId { get; init; }
}
