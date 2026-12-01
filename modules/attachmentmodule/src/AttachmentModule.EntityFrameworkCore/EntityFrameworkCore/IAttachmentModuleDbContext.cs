using AttachmentModule.Attachments;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace AttachmentModule.EntityFrameworkCore;

[ConnectionStringName(AttachmentModuleDbProperties.ConnectionStringName)]
public interface IAttachmentModuleDbContext : IEfCoreDbContext
{
    DbSet<Attachment> Attachment { get; }
}
