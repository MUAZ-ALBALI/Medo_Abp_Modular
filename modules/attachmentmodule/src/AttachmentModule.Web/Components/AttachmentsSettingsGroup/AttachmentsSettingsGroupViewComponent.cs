using AttachmentModule.Attachments;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace AttachmentModule.Web.Components.AttachmentsSettingsGroup;

public class AttachmentsSettingsGroupViewComponent : AbpViewComponent
{
    protected IAttachmentsSettingsAppService AttachmentsSettingsAppService { get; }

    public AttachmentsSettingsGroupViewComponent(IAttachmentsSettingsAppService attachmentsSettingsAppService)
    {
        AttachmentsSettingsAppService = attachmentsSettingsAppService;
    }

    public virtual async Task<IViewComponentResult> InvokeAsync()
    {
        var attachmentsSettings = await AttachmentsSettingsAppService.GetAsync();
        return View("~/Components/AttachmentsSettingsGroup/Default.cshtml", attachmentsSettings);
    }
}
