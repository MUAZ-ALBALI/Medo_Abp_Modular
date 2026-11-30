using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace NotificationModule.EntityFrameworkCore;

[DependsOn(
    typeof(NotificationModuleDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class NotificationModuleEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<NotificationModuleDbContext>(options =>
        {
            options.AddDefaultRepositories<INotificationModuleDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
        });
    }
}
