using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace BaseModule.EntityFrameworkCore;

[DependsOn(
    typeof(BaseModuleDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class BaseModuleEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<BaseModuleDbContext>(options =>
        {
            options.AddDefaultRepositories<IBaseModuleDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
        });
    }
}
