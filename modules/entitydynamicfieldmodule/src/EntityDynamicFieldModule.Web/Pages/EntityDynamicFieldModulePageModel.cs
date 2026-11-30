using EntityDynamicFieldModule.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace EntityDynamicFieldModule.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class EntityDynamicFieldModulePageModel : AbpPageModel
{
    protected EntityDynamicFieldModulePageModel()
    {
        LocalizationResourceType = typeof(EntityDynamicFieldModuleResource);
        ObjectMapperContext = typeof(EntityDynamicFieldModuleWebModule);
    }
}
