using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.UI.Widgets;

namespace NotificationModule.Web.Components.Notification;

[Widget(ScriptFiles = new[] { "/Components/Notification/Default.js" })]
public class NotificationViewComponent : AbpViewComponent
{
    public virtual IViewComponentResult Invoke()
    {
        return View("~/Components/Notification/Default.cshtml");
    }
}
