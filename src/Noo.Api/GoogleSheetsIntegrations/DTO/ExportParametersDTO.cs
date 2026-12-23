using System.Text.Json.Serialization;
using Noo.Api.Core.Security.Authorization;

namespace Noo.Api.GoogleSheetsIntegrations.DTO;

/// <summary>
/// Selection criteria for an export. Which members are required depends on the export type and
/// is validated by that type's profile.
/// </summary>
public record ExportParametersDTO
{
    [JsonPropertyName("role")]
    public UserRoles? Role { get; init; }

    [JsonPropertyName("courseId")]
    public Ulid? CourseId { get; init; }

    [JsonPropertyName("subjectId")]
    public Ulid? SubjectId { get; init; }

    [JsonPropertyName("createdFrom")]
    public DateTime? CreatedFrom { get; init; }

    [JsonPropertyName("createdTo")]
    public DateTime? CreatedTo { get; init; }

    [JsonPropertyName("pollId")]
    public Ulid? PollId { get; init; }

    [JsonPropertyName("studentId")]
    public Ulid? StudentId { get; init; }

    [JsonPropertyName("mentorId")]
    public Ulid? MentorId { get; init; }
}
