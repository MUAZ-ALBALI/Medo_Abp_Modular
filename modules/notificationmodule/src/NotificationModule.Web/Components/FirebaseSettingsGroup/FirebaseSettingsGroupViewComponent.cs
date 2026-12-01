using Microsoft.AspNetCore.Mvc;
using NotificationModule.Firebase;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace NotificationModule.Web.Components.FirebaseSettingsGroup;

public class FirebaseSettingsGroupViewComponent : AbpViewComponent
{
    protected IFirebaseSettingsAppService FirebaseSettingsAppService { get; }

    public FirebaseSettingsGroupViewComponent(IFirebaseSettingsAppService firebaseSettingsAppService)
    {
        FirebaseSettingsAppService = firebaseSettingsAppService;
    }

    public virtual async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await FirebaseSettingsAppService.GetAsync();
        return View("~/Components/FirebaseSettingsGroup/Default.cshtml", settings);
    }
}