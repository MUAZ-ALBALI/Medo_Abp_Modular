using System;

namespace AttachmentModule.Attachments;

[Serializable]
public class AttachmentReProcessedEto
{
    public AttachmentEto AttachmentEto { get; set; }

    public AttachmentReProcessedEto(AttachmentEto attachmentEto)
    {
        AttachmentEto = attachmentEto;
    }
}
