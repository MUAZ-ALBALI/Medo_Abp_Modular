using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using Volo.Abp.AuditLogging;
using Volo.Abp.EntityFrameworkCore;

namespace Medo.EntityFrameworkCore.AuditLogging;

//Custom For Medo

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class AbpAuditLoggingDbContextFactory : IDesignTimeDbContextFactory<AbpAuditLoggingDbContext>
{
    public AbpAuditLoggingDbContext CreateDbContext(string[] args)
    {
        // https://www.npgsql.org/efcore/release-notes/6.0.html#opting-out-of-the-new-timestamp-mapping-logic
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<AbpAuditLoggingDbContext>()
            .UseNpgsql(configuration.GetConnectionString(AbpAuditLoggingDbProperties.ConnectionStringName), o =>
                o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));

        return new AbpAuditLoggingDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Medo.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
