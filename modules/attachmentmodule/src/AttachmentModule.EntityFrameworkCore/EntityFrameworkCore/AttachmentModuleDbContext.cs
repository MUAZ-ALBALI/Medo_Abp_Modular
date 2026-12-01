using AttachmentModule.Attachments;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace AttachmentModule.EntityFrameworkCore;

[ConnectionStringName(AttachmentModuleDbProperties.ConnectionStringName)]
public class AttachmentModuleDbContext : AbpDbContext<AttachmentModuleDbContext>, IAttachmentModuleDbContext
{
    public DbSet<Attachment> Attachment { get; set; }

    public AttachmentModuleDbContext(DbContextOptions<AttachmentModuleDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureAttachmentModule();
    }
}
