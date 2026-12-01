using BaseModule.Attachments;
using System.Linq;
using System.Threading.Tasks;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.FileBox;

public class EntityDynamicFieldAttachmentSettingProvider : IAttachmentSettingProvider
{
    private readonly FileBoxDynamicFieldTypeProvider _fileBoxDynamicFieldTypeProvider;
    private readonly IEntityDynamicFieldRepository _entityDynamicFieldRepository;

    public EntityDynamicFieldAttachmentSettingProvider(
        FileBoxDynamicFieldTypeProvider fileBoxDynamicFieldTypeProvider,
        IEntityDynamicFieldRepository entityDynamicFieldRepository)
    {
        _fileBoxDynamicFieldTypeProvider = fileBoxDynamicFieldTypeProvider;
        _entityDynamicFieldRepository = entityDynamicFieldRepository;
    }

    public async Task<BaseAttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner, string param)
    {
        var attrCode = param.Split(FileBoxDynamicFieldTypeProviderKey.OwnerIdSeparator)?.LastOrDefault();
        var entityDynamicField = await _entityDynamicFieldRepository.GetAsync(x => x.Code == attrCode);

        var configurations = _fileBoxDynamicFieldTypeProvider.GetConfigurations<BaseAttachmentsSettingsDto>(entityDynamicField);

        return configurations;
    }
}