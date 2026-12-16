using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Noo.Api.Platform.DTO;

public record UpdatePlatformSettingsDTO
{
    [JsonPropertyName("shopLink")]
    [Url]
    [MaxLength(255)]
    public string? ShopLink { get; set; }

    [JsonPropertyName("privacyPolicyLink")]
    [Url]
    [MaxLength(255)]
    public string? PrivacyPolicyLink { get; set; }

    [JsonPropertyName("termsLink")]
    [Url]
    [MaxLength(255)]
    public string? TermsLink { get; set; }

    [JsonPropertyName("supportChatLink")]
    [Url]
    [MaxLength(255)]
    public string? SupportChatLink { get; set; }

    [JsonPropertyName("supportChatName")]
    [MaxLength(255)]
    public string? SupportChatName { get; set; }

    [JsonPropertyName("supportEmail")]
    [EmailAddress]
    [MaxLength(255)]
    public string? SupportEmail { get; set; }

    [JsonPropertyName("supportResponseTime")]
    [MaxLength(255)]
    public string? SupportResponseTime { get; set; }
}
