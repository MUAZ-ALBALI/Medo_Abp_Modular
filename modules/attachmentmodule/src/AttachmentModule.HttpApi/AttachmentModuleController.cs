using AttachmentModule.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace AttachmentModule;

public abstract class AttachmentModuleController : AbpControllerBase
{
    protected AttachmentModuleController()
    {
        LocalizationResource = typeof(AttachmentModuleResource);
    }
}
