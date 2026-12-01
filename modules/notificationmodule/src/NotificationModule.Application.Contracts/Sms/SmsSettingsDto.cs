using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NotificationModule.Sms;

public class SmsSettingsDto
{
    public bool IsEnabled { get; set; }

    [Required]
    [Range(0, 10)]
    public int MaxAttempts { get; set; }

    [Required]
    public string ApiKey { get; set; }

    [Required]
    public string ApiSecret { get; set; }

    public string ActiveProvider { get; set; }

    public List<string> SmsProvider { get; set; }
}
