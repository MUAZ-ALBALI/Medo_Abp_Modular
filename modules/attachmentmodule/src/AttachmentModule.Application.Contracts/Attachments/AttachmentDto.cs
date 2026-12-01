using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;

namespace AttachmentModule.Attachments;

public class AttachmentDto : AuditedEntityDto<Guid>
{
    [System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
    public AttachmentType AttachmentType { get; set; }

    public string AttachmentOwner { get; set; }

    public string OwnerId { get; set; }

    public string BlobId { get; set; }

    public long Length { get; set; }

    public string ContentType { get; set; }

    public string FileName { get; set; }

    public string Extension { get; set; }

    public string Path { get; set; }
    public string PreviewPath { get; set; }
}

public class UploadFile
{
    public string qqfilename { get; set; }

    public IRemoteStreamContent qqfile { get; set; }

    [Required]
    public string ownerId { get; set; }

    [Required]
    public string attachmentOwner { get; set; }
}

public class FineUploadFile : UploadFile
{
    public string qquuid { get; set; }
    public long qqtotalfilesize { get; set; }
}
