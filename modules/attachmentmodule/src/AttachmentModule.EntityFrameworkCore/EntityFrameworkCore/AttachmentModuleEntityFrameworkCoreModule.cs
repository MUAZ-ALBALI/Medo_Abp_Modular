using BaseModule.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace AttachmentModule.EntityFrameworkCore;

[DependsOn(
    typeof(BaseModuleEntityFrameworkCoreModule),
    typeof(AttachmentModuleDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class AttachmentModuleEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<AttachmentModuleDbContext>(options =>
        {
            options.AddDefaultRepositories<IAttachmentModuleDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
        });
    }
}
