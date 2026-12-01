using BaseModule.Attachments;
using System;

namespace AttachmentModule.Attachments;

public class AttachmentBackgroundJobArgs
{
    public Guid? TenantId { get; set; }
    public Guid IdentityUserId { get; set; }
    public string AttachmentOwner { get; set; }
    public AttachmentsSettingsDto AttachmentsSettings { get; set; }
}