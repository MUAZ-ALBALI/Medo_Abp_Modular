using BaseModule.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule.EntityFrameworkCore;

[DependsOn(
    typeof(BaseModuleEntityFrameworkCoreModule),
    typeof(EntityDynamicFieldModuleDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class EntityDynamicFieldModuleEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<EntityDynamicFieldModuleDbContext>(options =>
        {
            options.AddDefaultRepositories<IEntityDynamicFieldModuleDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
        });
    }
}
