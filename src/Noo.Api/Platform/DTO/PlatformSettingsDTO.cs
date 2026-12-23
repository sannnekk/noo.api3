using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.Platform.DTO;

public record PlatformSettingsDTO
{
    [Required]
    [JsonPropertyName("_entityName")]
    public string EntityName => "PlatformSettings";

    [Required]
    [JsonPropertyName("shopLink")]
    public string ShopLink { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("privacyPolicyLink")]
    public string PrivacyPolicyLink { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("termsLink")]
    public string TermsLink { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("supportChatLink")]
    public string SupportChatLink { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("supportChatName")]
    public string SupportChatName { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("supportEmail")]
    public string SupportEmail { get; init; } = string.Empty;

    [Required]
    [JsonPropertyName("supportResponseTime")]
    public string SupportResponseTime { get; init; } = string.Empty;
}
