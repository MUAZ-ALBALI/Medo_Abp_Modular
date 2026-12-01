using AttachmentModule.Attachments;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace AttachmentModule.EntityFrameworkCore;

public static class AttachmentModuleDbContextModelCreatingExtensions
{
    public static void ConfigureAttachmentModule(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<Attachment>(b =>
        {
            b.ToTable(AttachmentModuleDbProperties.DbTablePrefix + nameof(Attachment), AttachmentModuleDbProperties.DbSchema);

            b.ConfigureByConvention();

            b.HasIndex(x => x.TenantId);

            b.HasIndex(x => x.AttachmentOwner);
            b.HasIndex(x => x.OwnerId);
        });
    }
}
