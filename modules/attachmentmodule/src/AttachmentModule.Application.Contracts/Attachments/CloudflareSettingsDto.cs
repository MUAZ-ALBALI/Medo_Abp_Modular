using System.ComponentModel.DataAnnotations;

namespace AttachmentModule.Attachments;

public class CloudflareSettingsDto
{
    public bool IsEnabled { get; set; }

    [Required]
    public string AccountId { get; set; }

    [Required]
    public string AccountHash { get; set; }

    [Required]
    public string ApiToken { get; set; }
}
