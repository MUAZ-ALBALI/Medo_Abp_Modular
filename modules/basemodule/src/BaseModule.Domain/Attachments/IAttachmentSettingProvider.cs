using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace BaseModule.Attachments;

public interface IAttachmentSettingProvider : IScopedDependency
{
    Task<BaseAttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner, string param);
}