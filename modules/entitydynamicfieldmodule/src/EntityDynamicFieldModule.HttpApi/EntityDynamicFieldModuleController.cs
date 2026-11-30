using EntityDynamicFieldModule.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace EntityDynamicFieldModule;

public abstract class EntityDynamicFieldModuleController : AbpControllerBase
{
    protected EntityDynamicFieldModuleController()
    {
        LocalizationResource = typeof(EntityDynamicFieldModuleResource);
    }
}
