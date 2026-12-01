using Microsoft.AspNetCore.Mvc;
using NotificationModule.Notifications;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace NotificationModule.Web.Components.NotificationSettingsGroup;

public class NotificationSettingsGroupViewComponent : AbpViewComponent
{
    protected INotificationSettingsAppService NotificationSettingsAppService { get; }

    public NotificationSettingsGroupViewComponent(INotificationSettingsAppService firebaseSettingsAppService)
    {
        NotificationSettingsAppService = firebaseSettingsAppService;
    }

    public virtual async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await NotificationSettingsAppService.GetAsync();
        return View("~/Components/NotificationSettingsGroup/Default.cshtml", settings);
    }
}