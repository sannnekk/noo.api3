using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.Courses.DTO;

public record UpdateCourseDTO
{
    [JsonPropertyName("name")]
    [MaxLength(255)]
    public string? Name { get; init; } = string.Empty;

    [JsonPropertyName("startDate")]
    public DateTime? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; init; }

    [JsonPropertyName("description")]
    [MaxLength(500)]
    public string? Description { get; init; }

    [JsonPropertyName("thumbnailId")]
    public Ulid? ThumbnailId { get; init; }

    [JsonPropertyName("subjectId")]
    public Ulid? SubjectId { get; init; }

    [JsonPropertyName("isArchived")]
    public bool? IsArchived { get; init; }

    [JsonPropertyName("isPublic")]
    public bool? IsPublic { get; init; }

    [JsonPropertyName("authorIds")]
    public IEnumerable<Ulid>? AuthorIds { get; init; }

    [JsonPropertyName("chapters")]
    public IDictionary<string, UpdateCourseChapterDTO>? Chapters { get; init; }
}
