using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace AttachmentModule.Attachments;

public interface ICloudflareSettingsAppService : IApplicationService
{
    Task<CloudflareSettingsDto> GetAsync();

    Task UpdateAsync(CloudflareSettingsDto input);
}
