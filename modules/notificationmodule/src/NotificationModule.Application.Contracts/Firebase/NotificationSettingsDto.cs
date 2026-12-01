using System.ComponentModel.DataAnnotations;

namespace NotificationModule.Firebase;

public class FirebaseSettingsDto
{
    [Required]
    public string ApiKey { get; set; }
    [Required]
    public string AuthDomain { get; set; }
    [Required]
    public string ProjectId { get; set; }
    [Required]
    public string StorageBucket { get; set; }
    [Required]
    public string MessagingSenderId { get; set; }
    [Required]
    public string AppId { get; set; }
    [Required]
    public string MeasurementId { get; set; }
    [Required]
    public string VapidKey { get; set; }

    public string CredentialFileBlobId { get; set; }

    public bool IsEnabled { get; set; }
}

public class FirebaseScriptSettingDto
{
    public string ApiKey { get; set; }
    public string AuthDomain { get; set; }
    public string ProjectId { get; set; }
    public string StorageBucket { get; set; }
    public string MessagingSenderId { get; set; }
    public string AppId { get; set; }
    public string MeasurementId { get; set; }
    public string VapidKey { get; set; }

    public bool IsEnabled { get; set; }
}
