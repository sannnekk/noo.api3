using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Subjects.DTO;

namespace Noo.Api.SavedTasks.DTO;

public record SavedTaskSubjectDTO
{
    /// <summary>
    /// Null for tasks whose work has a deleted subject
    /// </summary>
    [JsonPropertyName("subject")]
    public SubjectDTO? Subject { get; init; }

    [Required]
    [JsonPropertyName("savedTaskCount")]
    public int SavedTaskCount { get; init; }
}
