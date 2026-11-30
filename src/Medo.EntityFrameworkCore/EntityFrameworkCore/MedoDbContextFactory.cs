using Microsoft.EntityFrameworkCore;

namespace Medo.EntityFrameworkCore;

public class MedoDbContextFactory :
    MedoDbContextFactoryBase<MedoDbContext>
{
    protected override MedoDbContext CreateDbContext(
        DbContextOptions<MedoDbContext> dbContextOptions)
    {
        return new MedoDbContext(dbContextOptions);
    }
}
