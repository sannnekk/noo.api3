using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Noo.Api.GoogleSheetsIntegrations.Types;

namespace Noo.Api.GoogleSheetsIntegrations.DTO;

public record GoogleSheetsIntegrationDTO
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "GoogleSheetsIntegration";

    [Required]
    [JsonPropertyName("id")]
    public Ulid Id { get; init; }

    [Required]
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("type")]
    public GoogleSheetsIntegrationType Type { get; init; } = default!;

    [Required]
    [JsonPropertyName("parameters")]
    public ExportParametersDTO Parameters { get; init; } = new();

    [Required]
    [JsonPropertyName("schedule")]
    public GoogleSheetsIntegrationSchedule Schedule { get; init; }

    [JsonPropertyName("nextRunAt")]
    public DateTime? NextRunAt { get; init; }

    [JsonPropertyName("lastRunAt")]
    public DateTime? LastRunAt { get; init; }

    [Required]
    [JsonPropertyName("status")]
    public GoogleSheetsIntegrationStatus Status { get; init; } =
        GoogleSheetsIntegrationStatus.Active;

    [Required]
    [JsonPropertyName("runState")]
    public GoogleSheetsIntegrationRunState RunState { get; init; }

    [JsonPropertyName("lastErrorText")]
    public string? LastErrorText { get; init; }

    [JsonPropertyName("lastRowCount")]
    public int? LastRowCount { get; init; }

    [JsonPropertyName("googleAccount")]
    public string? GoogleAccount { get; init; }

    [JsonPropertyName("spreadsheetUrl")]
    public string? SpreadsheetUrl { get; init; }

    [Required]
    [JsonPropertyName("ownerId")]
    public Ulid OwnerId { get; init; }

    [Required]
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; init; }
}
