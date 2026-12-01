using Microsoft.AspNetCore.Mvc;
using NotificationModule.Sms;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace NotificationModule.Web.Components.SmsSettingsGroup;

public class SmsSettingsGroupViewComponent : AbpViewComponent
{
    protected ISmsSettingsAppService SmsSettingsAppService { get; }

    public SmsSettingsGroupViewComponent(ISmsSettingsAppService smsSettingsAppService)
    {
        SmsSettingsAppService = smsSettingsAppService;
    }

    public virtual async Task<IViewComponentResult> InvokeAsync()
    {
        var SmsSettings = await SmsSettingsAppService.GetAsync();
        return View("~/Components/SmsSettingsGroup/Default.cshtml", SmsSettings);
    }
}
