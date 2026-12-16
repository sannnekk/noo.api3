using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Noo.Api.Core.DataAbstraction;
using Noo.Api.Core.DataAbstraction.Model;
using Noo.Api.Core.DataAbstraction.Model.Attributes;

namespace Noo.Api.Platform.Models;

[Model("platform_settings")]
public class PlatformSettingsModel : BaseModel
{
    /// <summary>
    /// The id of the one only settings row.
    /// </summary>
    public static readonly Ulid SingletonId = Ulid.Parse("00000000000000000000000000");

    [Column("shop_link", TypeName = DbDataTypes.Varchar255)]
    [Required]
    [MaxLength(255)]
    public string ShopLink { get; set; } = "https://no-os.ru";

    [Column("privacy_policy_link", TypeName = DbDataTypes.Varchar255)]
    [Required]
    [MaxLength(255)]
    public string PrivacyPolicyLink { get; set; } = "https://no-os.ru/confidentiality";

    [Column("terms_link", TypeName = DbDataTypes.Varchar255)]
    [Required]
    [MaxLength(255)]
    public string TermsLink { get; set; } = "https://no-os.ru/oferta";

    [Column("support_chat_link", TypeName = DbDataTypes.Varchar255)]
    [Required]
    [MaxLength(255)]
    public string SupportChatLink { get; set; } = "https://t.me/+oACQzPflwZQ1ODRi";

    [Column("support_chat_name", TypeName = DbDataTypes.Varchar255)]
    [Required]
    [MaxLength(255)]
    public string SupportChatName { get; set; } = "@noo_support_chat";

    [Column("support_email", TypeName = DbDataTypes.Varchar255)]
    [Required]
    [MaxLength(255)]
    public string SupportEmail { get; set; } = "noohelp@mail.ru";

    [Column("support_response_time", TypeName = DbDataTypes.Varchar255)]
    [Required]
    [MaxLength(255)]
    public string SupportResponseTime { get; set; } = "Обычно отвечаем в течение дня";
}
