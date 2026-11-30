using EntityDynamicFieldModule.Localization;
using Volo.Abp.Application.Services;

namespace EntityDynamicFieldModule;

public abstract class EntityDynamicFieldModuleAppService : ApplicationService
{
    protected EntityDynamicFieldModuleAppService()
    {
        LocalizationResource = typeof(EntityDynamicFieldModuleResource);
        ObjectMapperContext = typeof(EntityDynamicFieldModuleApplicationModule);
    }
}
