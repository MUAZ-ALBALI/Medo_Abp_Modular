using System.ComponentModel.DataAnnotations;

namespace AttachmentModule.Attachments;

public enum AttachmentType
{
    [Display(Name = "Enum:AttachmentType.0")]
    Document = 0,

    [Display(Name = "Enum:AttachmentType.10")]
    PDF = 10,

    [Display(Name = "Enum:AttachmentType.20")]
    Photo = 20,

    [Display(Name = "Enum:AttachmentType.30")]
    Video = 30,

    [Display(Name = "Enum:AttachmentType.40")]
    Audio = 40,
}