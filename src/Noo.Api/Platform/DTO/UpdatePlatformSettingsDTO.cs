using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.Platform.DTO;

public record UpdatePlatformSettingsDTO
{
    [JsonPropertyName("shopLink")]
    [Url]
    [MaxLength(255)]
    public string? ShopLink { get; init; }

    [JsonPropertyName("privacyPolicyLink")]
    [Url]
    [MaxLength(255)]
    public string? PrivacyPolicyLink { get; init; }

    [JsonPropertyName("termsLink")]
    [Url]
    [MaxLength(255)]
    public string? TermsLink { get; init; }

    [JsonPropertyName("supportChatLink")]
    [Url]
    [MaxLength(255)]
    public string? SupportChatLink { get; init; }

    [JsonPropertyName("supportChatName")]
    [MaxLength(255)]
    public string? SupportChatName { get; init; }

    [JsonPropertyName("supportEmail")]
    [EmailAddress]
    [MaxLength(255)]
    public string? SupportEmail { get; init; }

    [JsonPropertyName("supportResponseTime")]
    [MaxLength(255)]
    public string? SupportResponseTime { get; init; }
}
