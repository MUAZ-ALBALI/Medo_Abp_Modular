using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace NotificationModule.Web.Components.FirebaseScript;

public class FirebaseScriptViewComponent : AbpViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(string layout)
    {
        //if (layout != StandardLayouts.Application)
        //    return Content(string.Empty);

        return View("~/Components/FirebaseScript/Default.cshtml");
    }
}
