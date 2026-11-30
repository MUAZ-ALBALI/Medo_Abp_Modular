using BaseModule.Localization;
using Volo.Abp.Application.Services;

namespace BaseModule;

public abstract class BaseModuleAppService : ApplicationService
{
    protected BaseModuleAppService()
    {
        LocalizationResource = typeof(BaseModuleResource);
        ObjectMapperContext = typeof(BaseModuleApplicationModule);
    }
}
