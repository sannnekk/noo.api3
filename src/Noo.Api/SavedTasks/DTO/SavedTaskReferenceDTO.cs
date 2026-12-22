using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.SavedTasks.DTO;

public record SavedTaskReferenceDTO
{
    [Required]
    [JsonPropertyName("id")]
    public Ulid Id { get; init; }

    [Required]
    [JsonPropertyName("taskId")]
    public Ulid TaskId { get; init; }
}
