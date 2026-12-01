using AttachmentModule.Attachments;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace AttachmentModule.Web.Components.CloudflareSettingsGroup;

public class CloudflareSettingsGroupViewComponent : AbpViewComponent
{
    protected ICloudflareSettingsAppService CloudflareSettingsAppService { get; }

    public CloudflareSettingsGroupViewComponent(ICloudflareSettingsAppService cloudflareSettingsAppService)
    {
        CloudflareSettingsAppService = cloudflareSettingsAppService;
    }

    public virtual async Task<IViewComponentResult> InvokeAsync()
    {
        var CloudflareSettings = await CloudflareSettingsAppService.GetAsync();
        return View("~/Components/CloudflareSettingsGroup/Default.cshtml", CloudflareSettings);
    }
}
