using AttachmentModule.EntityFrameworkCore;
using BaseModule.EntityFrameworkCore;
using EntityDynamicFieldModule.EntityFrameworkCore;
using Medo.Authors;
using Medo.Books;
using Microsoft.EntityFrameworkCore;
using NotificationModule.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Gdpr;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.LanguageManagement.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TextTemplateManagement.EntityFrameworkCore;
using Volo.AIManagement.EntityFrameworkCore;
using Volo.Chat.EntityFrameworkCore;
using Volo.CmsKit.EntityFrameworkCore;
using Volo.FileManagement.EntityFrameworkCore;
using Volo.Saas.EntityFrameworkCore;

namespace Medo.EntityFrameworkCore;

public abstract class MedoDbContextBase<TDbContext> : AbpDbContext<TDbContext>
    where TDbContext : DbContext
{
    public DbSet<Author> Authors { get; set; }

    public DbSet<Book> Books { get; set; }

    public MedoDbContextBase(DbContextOptions<TDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        //Custom For Medo
        //builder.ConfigureAuditLogging();
        builder.ConfigureIdentityPro();
        builder.ConfigureOpenIddictPro();
        builder.ConfigureFeatureManagement();
        builder.ConfigureLanguageManagement();
        builder.ConfigureFileManagement();
        builder.ConfigureSaas();
        builder.ConfigureChat();
        builder.ConfigureTextTemplateManagement();
        builder.ConfigureBlobStoring();
        builder.ConfigureGdpr();
        builder.ConfigureCmsKit();
        builder.ConfigureCmsKitPro();
        builder.ConfigureAIManagement();

        //Custom For Medo
        #region Custom Added
        builder.ConfigureBaseModule();
        builder.ConfigureAttachmentModule();
        builder.ConfigureNotificationModule();
        builder.ConfigureEntityDynamicFieldModule();
        #endregion

        builder.Entity<Author>(b =>
        {
            b.ToTable(MedoConsts.DbTablePrefix + "Authors",
                MedoConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(x => x.Name).IsRequired().HasMaxLength(AuthorConsts.MaxNameLength);
            b.Property(x => x.ShortBio).HasMaxLength(AuthorConsts.MaxShortBioLength);
        });

        builder.Entity<Book>(b =>
        {
            b.ToTable(MedoConsts.DbTablePrefix + "Books",
                MedoConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(x => x.Name).IsRequired().HasMaxLength(128);
            b.HasOne<Author>().WithMany().HasForeignKey(x => x.AuthorId).IsRequired();

            b.ComplexCollection(x => x.Translations, p =>
            {
                p.ToJson();
            });
        });

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(MedoConsts.DbTablePrefix + "YourEntities", MedoConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        //if (builder.IsHostDatabase())
        //{
        //    /* Tip: Configure mappings like that for the entities only available in the host side,
        //     * but should not be in the tenant databases. */
        //}
    }
}
