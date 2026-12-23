using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.Media.DTO;
using Noo.Api.Subjects.DTO;
using Noo.Api.Users.DTO;

namespace Noo.Api.Courses.DTO;

public record CourseDTO : IHasPresignedMedia
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "Course";

    public IEnumerable<MediaDTO?> GetMediaForPresigning()
    {
        return PresignedMedia.Collect(Thumbnail);
    }

    [Required]
    [JsonPropertyName("id")]
    public Ulid Id { get; init; }

    [Required]
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("startDate")]
    public DateTime? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("thumbnailId")]
    public Ulid? ThumbnailId { get; init; }

    [JsonPropertyName("thumbnail")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MediaDTO? Thumbnail { get; init; }

    [JsonPropertyName("memberCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MemberCount { get; init; }

    [Required]
    [JsonPropertyName("isArchived")]
    public bool IsArchived { get; init; }

    /// <summary>
    /// Whether every student can reach this course without being assigned to it.
    /// </summary>
    [Required]
    [JsonPropertyName("isPublic")]
    public bool IsPublic { get; init; }

    [Required]
    [JsonPropertyName("subjectId")]
    public Ulid SubjectId { get; init; }

    [JsonPropertyName("subject")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SubjectDTO? Subject { get; init; }

    [JsonPropertyName("chapters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IEnumerable<CourseChapterDTO> Chapters { get; init; } = [];

    [JsonPropertyName("authors")]
    public IEnumerable<UserDTO> Authors { get; init; } = [];

    [Required]
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; init; }
}
