using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace Medo.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class MedoTenantDbContext : MedoDbContextBase<MedoTenantDbContext>
{
    public MedoTenantDbContext(DbContextOptions<MedoTenantDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.SetMultiTenancySide(MultiTenancySides.Tenant);

        base.OnModelCreating(builder);
    }
}
