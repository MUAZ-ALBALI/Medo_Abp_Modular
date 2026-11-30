using Medo.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Medo.Web.Pages;

public abstract class MedoPageModel : AbpPageModel
{
    protected MedoPageModel()
    {
        LocalizationResourceType = typeof(MedoResource);
    }
}
