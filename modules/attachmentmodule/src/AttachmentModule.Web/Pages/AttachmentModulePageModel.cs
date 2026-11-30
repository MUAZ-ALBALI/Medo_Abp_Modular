using AttachmentModule.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace AttachmentModule.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class AttachmentModulePageModel : AbpPageModel
{
    protected AttachmentModulePageModel()
    {
        LocalizationResourceType = typeof(AttachmentModuleResource);
        ObjectMapperContext = typeof(AttachmentModuleWebModule);
    }
}
