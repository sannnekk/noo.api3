using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Courses.DTO;
using Noo.Api.Subjects.DTO;

namespace Noo.Api.Works.Types;

public record WorkRelationDTO
{
    [Required]
    [JsonPropertyName("courseId")]
    public Ulid CourseId { get; init; }

    [Required]
    [JsonPropertyName("materialId")]
    public Ulid MaterialId { get; init; }

    [JsonPropertyName("subject")]
    public SubjectDTO? Subject { get; init; }

    [Required]
    [JsonPropertyName("path")]
    public IEnumerable<string> Path { get; init; } = null!;

    [Required]
    [JsonPropertyName("assignment")]
    public CourseWorkAssignmentDTO Assignment { get; init; } = null!;
}
