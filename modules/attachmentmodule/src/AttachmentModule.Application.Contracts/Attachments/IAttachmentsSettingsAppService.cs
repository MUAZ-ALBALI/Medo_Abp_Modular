using BaseModule.Attachments;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace AttachmentModule.Attachments;

public interface IAttachmentsSettingsAppService : IApplicationService
{
    Task<List<AttachmentsSettingsDto>> GetAsync();

    Task UpdateAsync(List<AttachmentsSettingsDto> input);

    Task<string> ProcessFilesAsync(string attachmentOwner);
}
