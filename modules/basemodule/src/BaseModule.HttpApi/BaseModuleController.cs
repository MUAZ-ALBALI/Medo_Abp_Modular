using BaseModule.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BaseModule;

public abstract class BaseModuleController : AbpControllerBase
{
    protected BaseModuleController()
    {
        LocalizationResource = typeof(BaseModuleResource);
    }
}
