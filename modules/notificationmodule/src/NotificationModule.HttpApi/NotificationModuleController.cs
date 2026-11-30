using NotificationModule.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace NotificationModule;

public abstract class NotificationModuleController : AbpControllerBase
{
    protected NotificationModuleController()
    {
        LocalizationResource = typeof(NotificationModuleResource);
    }
}
