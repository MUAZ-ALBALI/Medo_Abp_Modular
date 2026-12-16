using BaseModule.Attachments;
using System;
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
        //TODO: check following with frontend team, because the owner id is generated in frontend
        // Owner id: {EntityName}|{EntityId}|{FieldCode} for a top level field,
        // {EntityName}|{EntityId}|{SectionPath}|{FieldId} for a field inside a Repeater section
        // (codes are only unique among siblings, so nested fields are found by Id).
        var parts = param?.Split(FileBoxDynamicFieldTypeProviderKey.OwnerIdSeparator) ?? [];
        if (parts.Length < 3)
            throw new ArgumentException($"Invalid dynamic field attachment owner id: '{param}'.", nameof(param));

        var entityName = parts[0];
        var last = parts[^1];

        // Both lookups are limited to the entity named in the owner id, so an owner id can't reach another entity's field settings.
        var entityDynamicField = Guid.TryParse(last, out var fieldId)
            ? await _entityDynamicFieldRepository.GetAsync(x => x.Id == fieldId && x.EntityName == entityName)
            : await _entityDynamicFieldRepository.GetAsync(x => x.Code == last && x.ParentId == null && x.EntityName == entityName);

        var configurations = _fileBoxDynamicFieldTypeProvider.GetConfigurations<BaseAttachmentsSettingsDto>(entityDynamicField);

        return configurations;
    }
}