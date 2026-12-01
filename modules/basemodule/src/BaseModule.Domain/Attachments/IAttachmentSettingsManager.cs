using System.Threading.Tasks;

namespace BaseModule.Attachments;

public interface IAttachmentSettingsManager
{
    Task<AttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner);
}