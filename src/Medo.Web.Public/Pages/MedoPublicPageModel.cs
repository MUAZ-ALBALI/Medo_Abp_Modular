using Medo.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Medo.Web.Public.Pages;

/* Inherit your Page Model classes from this class.
 */
public abstract class MedoPublicPageModel : AbpPageModel
{
    protected MedoPublicPageModel()
    {
        LocalizationResourceType = typeof(MedoResource);
    }
}
