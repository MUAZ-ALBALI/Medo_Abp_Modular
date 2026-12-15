using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Textarea;

public class TextareaDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            TextareaDynamicFieldTypeProviderKey.Name,
            TextareaDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(TextareaDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        var configurations = GetConfigurations<TextareaDynamicFieldTypeConfigurations>(metadata);

        if (configurations.MinLength > configurations.MaxLength)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.TextareaInvalidMaxLength)
                .WithData("item", metadata.Name);
        }

        return Task.CompletedTask;
    }

    public override Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues)
    {
        var value = dynamicFieldValues.DynamicFieldValues[metadata.Code]?.ToString();
        var isEmptyValue = value.IsNullOrWhiteSpace();

        if (metadata.IsRequired && isEmptyValue)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        if (isEmptyValue)
        {
            return Task.CompletedTask;
        }

        var configurations = GetConfigurations<TextareaDynamicFieldTypeConfigurations>(metadata);

        if (value.Length < configurations.MinLength || value.Length > configurations.MaxLength)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.TextareaInvalidValueLength)
                .WithData("item", metadata.Name)
                .WithData("min", configurations.MinLength)
                .WithData("max", configurations.MaxLength);
        }

        return Task.CompletedTask;
    }

    public override Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return Task.FromResult<object>(new TextareaDynamicFieldTypeConfigurations());
    }
}