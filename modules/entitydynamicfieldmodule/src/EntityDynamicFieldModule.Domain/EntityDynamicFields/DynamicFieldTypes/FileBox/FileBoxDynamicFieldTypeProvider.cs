using BaseModule.Attachments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.FileBox;

public class FileBoxDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    private readonly IAttachmentSettingsManager _attachmentSettingsManager;

    public FileBoxDynamicFieldTypeProvider(IAttachmentSettingsManager attachmentSettingsManager)
    {
        _attachmentSettingsManager = attachmentSettingsManager;
    }

    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            FileBoxDynamicFieldTypeProviderKey.Name,
            FileBoxDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(FileBoxDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override async Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        var configurations = GetConfigurations<FileBoxDynamicFieldTypeConfigurations>(metadata);

        var settings = await _attachmentSettingsManager.GetSettingsAsync(EntityDynamicFieldsAttachmentOwner.EntityDynamicField_FileBox);

        if (configurations.ItemLimit > settings.ItemLimit)
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.FileBoxInvalidItemLimit)
                .WithData("item", metadata.Name)
                .WithData("itemLimit", settings.ItemLimit);

        var allowedExtensions_settings = settings.AllowedExtensions?.Split(",", StringSplitOptions.RemoveEmptyEntries);
        var allowedExtensions_configurations = configurations.AllowedExtensions?.Split(",", StringSplitOptions.RemoveEmptyEntries);
        if (!allowedExtensions_settings.IsNullOrEmpty() &&
            !allowedExtensions_configurations.IsNullOrEmpty() &&
            allowedExtensions_configurations.Any(x => !allowedExtensions_settings.Contains(x)))
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.FileBoxInvalidAllowedExtensions)
                .WithData("item", metadata.Name)
                .WithData("allowedExtensions", settings.AllowedExtensions);

        if (configurations.SizeLimit > settings.SizeLimit)
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.FileBoxInvalidSizeLimit)
              .WithData("item", metadata.Name)
              .WithData("sizeLimit", settings.SizeLimit);
    }

    public override async Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues)
    {
        var exist = dynamicFieldValues.DynamicFieldValues.TryGetValue(metadata.Code, out var _value);
        var value = _value?.ToString();
        var isEmptyValue = !exist || value.IsNullOrWhiteSpace();

        if (metadata.IsRequired && isEmptyValue)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        if (isEmptyValue)
        {
            return;
        }

        var configurations = GetConfigurations<FileBoxDynamicFieldTypeConfigurations>(metadata);

        if (configurations.ItemLimit < value.Split(FileBoxDynamicFieldTypeProviderKey.FileIdSeparator, StringSplitOptions.RemoveEmptyEntries).Length)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.FileBoxInvalidValue)
                .WithData("item", metadata.Name)
                .WithData("itemLimit", configurations.ItemLimit);
        }

        return;
    }

    public override async Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        var settings = await _attachmentSettingsManager.GetSettingsAsync(EntityDynamicFieldsAttachmentOwner.EntityDynamicField_FileBox);

        return new FileBoxDynamicFieldTypeConfigurations
        {
            AcceptFiles = settings.AcceptFiles,
            AllowedExtensions = settings.AllowedExtensions,
            ItemLimit = settings.ItemLimit,
            SizeLimit = settings.SizeLimit
        };
    }
}