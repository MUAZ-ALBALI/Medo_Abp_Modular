using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace BaseModule.Web.Components.HeadScript;

public class HeadScriptViewComponent : AbpViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(string layout)
    {
        return View("~/Components/HeadScript/Default.cshtml");
    }
}
