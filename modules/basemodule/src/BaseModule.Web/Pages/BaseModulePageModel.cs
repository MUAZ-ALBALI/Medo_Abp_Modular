using BaseModule.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace BaseModule.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class BaseModulePageModel : AbpPageModel
{
    protected BaseModulePageModel()
    {
        LocalizationResourceType = typeof(BaseModuleResource);
        ObjectMapperContext = typeof(BaseModuleWebModule);
    }
}
