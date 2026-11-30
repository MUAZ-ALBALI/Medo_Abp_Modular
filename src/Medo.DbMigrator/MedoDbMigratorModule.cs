using Medo.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Medo.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(MedoEntityFrameworkCoreModule),
    typeof(MedoApplicationContractsModule)
)]
public class MedoDbMigratorModule : AbpModule
{
}
