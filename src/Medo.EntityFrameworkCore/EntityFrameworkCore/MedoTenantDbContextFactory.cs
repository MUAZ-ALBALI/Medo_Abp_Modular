using Microsoft.EntityFrameworkCore;

namespace Medo.EntityFrameworkCore;

public class MedoTenantDbContextFactory :
    MedoDbContextFactoryBase<MedoTenantDbContext>
{
    public MedoTenantDbContextFactory()
        : base("TenantDevelopmentTime")
    {

    }

    protected override MedoTenantDbContext CreateDbContext(
        DbContextOptions<MedoTenantDbContext> dbContextOptions)
    {
        return new MedoTenantDbContext(dbContextOptions);
    }
}
