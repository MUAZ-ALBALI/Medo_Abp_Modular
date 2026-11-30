using AttachmentModule.Localization;
using Volo.Abp.Application.Services;

namespace AttachmentModule;

public abstract class AttachmentModuleAppService : ApplicationService
{
    protected AttachmentModuleAppService()
    {
        LocalizationResource = typeof(AttachmentModuleResource);
        ObjectMapperContext = typeof(AttachmentModuleApplicationModule);
    }
}
