using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.SavedTasks.DTO;

public record SavedTaskAnswerCheckDTO
{
    [Required]
    [JsonPropertyName("score")]
    public int Score { get; init; }

    [Required]
    [JsonPropertyName("maxScore")]
    public int MaxScore { get; init; }

    [Required]
    [JsonPropertyName("isCorrect")]
    public bool IsCorrect { get; init; }
}
