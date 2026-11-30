using NotificationModule.Localization;
using Volo.Abp.Application.Services;

namespace NotificationModule;

public abstract class NotificationModuleAppService : ApplicationService
{
    protected NotificationModuleAppService()
    {
        LocalizationResource = typeof(NotificationModuleResource);
        ObjectMapperContext = typeof(NotificationModuleApplicationModule);
    }
}
