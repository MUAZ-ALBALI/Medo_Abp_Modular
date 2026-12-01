using AttachmentModule.Cache;
using BaseModule.Cache;
using JetBrains.Annotations;
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace AttachmentModule.Attachments;

public class Attachment : AuditedEntity<Guid>, IMultiTenant, ICacheableEntity
{
    public Attachment()
    {
    }

    public Attachment(Guid id, AttachmentType attachmentType, [NotNull] string attachmentOwner, [NotNull] string ownerId)
    {
        Id = id;
        AttachmentType = attachmentType;
        AttachmentOwner = attachmentOwner;
        OwnerId = ownerId;
    }

    public string[] CacheKeys => [
        string.Format(AttachmentsCacheKey.AttachmentById, Id),
        string.Format(AttachmentsCacheKey.Attachment, AttachmentOwner, OwnerId),
        string.Format(AttachmentsCacheKey.Attachments, AttachmentOwner, OwnerId)];

    public new Guid Id { get; set; }
    public Guid? TenantId { get; set; }

    public AttachmentType AttachmentType { get; set; }

    [Required]
    public string AttachmentOwner { get; set; }

    [Required]
    public string OwnerId { get; set; }

    public string BlobId { get; set; }

    public long Length { get; set; }

    public string ContentType { get; set; }

    public string FileName { get; set; }

    public string Extension { get; set; }

    public string CdnPath { get; set; }

    public bool Compressed { get; set; }
    public DateTime? LastProcess { get; set; }

    //public string Path { get { return $"/api/attachment-module/file/{Id}{Extension}"; } }
    public string Path
    { get { return CdnPath ?? $"/api/attachment-module/file/blob/{AttachmentOwner}/{BlobId}"; } }

    public string PreviewPath
    { get { return $"/api/attachment-module/file/default{Extension}"; } }
}

[Serializable]
public class AttachmentEto : IMultiTenant
{
    public Guid Id { get; set; }
    public Guid? TenantId { get; set; }

    public AttachmentType AttachmentType { get; set; }

    public string AttachmentOwner { get; set; }

    public string OwnerId { get; set; }

    public string BlobId { get; set; }

    public long Length { get; set; }

    public string ContentType { get; set; }

    public string FileName { get; set; }

    public string Extension { get; set; }

    public string CdnPath { get; set; }

    public bool Compressed { get; set; }
    public DateTime? LastProcess { get; set; }

    public string Path { get; set; }

    public string PreviewPath { get; set; }
}
