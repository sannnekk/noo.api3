using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.Auth.External.DTO;

public record ExternalAuthCallbackDTO
{
    /// <summary>
    /// The callback query string as the browser received it
    /// </summary>
    [Required]
    [JsonPropertyName("parameters")]
    public Dictionary<string, string> Parameters { get; init; } = [];
}
