using Microsoft.EntityFrameworkCore;
using NotificationModule.Notifications;
using NotificationModule.UserDevices;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace NotificationModule.EntityFrameworkCore;

public static class NotificationModuleDbContextModelCreatingExtensions
{
    public static void ConfigureNotificationModule(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<UserDevice>(b =>
        {
            b.ToTable(NotificationModuleDbProperties.DbTablePrefix + nameof(UserDevice), NotificationModuleDbProperties.DbSchema);

            b.ConfigureByConvention();

            b.HasIndex(x => x.TenantId);

            // Add an index instead of a foreign key because this module does not
            // depend on AbpIdentityEntityFrameworkCoreModule.
            // Configuring the foreign key would cause EF Core model validation errors.
            b.HasIndex(x => x.IdentityUserId);
            //b.HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.IdentityUserId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Notification>(b =>
        {
            b.ToTable(NotificationModuleDbProperties.DbTablePrefix + nameof(Notification), NotificationModuleDbProperties.DbSchema);

            b.ConfigureByConvention();

            b.HasIndex(x => x.TenantId);

            // Add an index instead of a foreign key because this module does not
            // depend on AbpIdentityEntityFrameworkCoreModule.
            // Configuring the foreign key would cause EF Core model validation errors.
            b.HasIndex(x => x.IdentityUserId);
            //b.HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.IdentityUserId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Sms.Sms>(b =>
        {
            b.ToTable(NotificationModuleDbProperties.DbTablePrefix + nameof(Sms.Sms), NotificationModuleDbProperties.DbSchema);

            b.ConfigureByConvention();

            b.HasIndex(x => x.TenantId);
        });
    }
}
