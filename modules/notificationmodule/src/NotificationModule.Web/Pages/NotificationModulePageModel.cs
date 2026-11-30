using NotificationModule.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace NotificationModule.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class NotificationModulePageModel : AbpPageModel
{
    protected NotificationModulePageModel()
    {
        LocalizationResourceType = typeof(NotificationModuleResource);
        ObjectMapperContext = typeof(NotificationModuleWebModule);
    }
}
