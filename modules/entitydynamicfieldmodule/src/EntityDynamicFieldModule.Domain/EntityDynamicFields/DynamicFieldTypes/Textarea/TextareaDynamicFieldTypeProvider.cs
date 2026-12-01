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

        if (configurations.MinLength.HasValue && configurations.MaxLength.HasValue &&
            configurations.MinLength > configurations.MaxLength)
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

        var configurations = GetConfigurations<TextareaDynamicFieldTypeConfigurations>(metadata);

        if (configurations.MinLength.HasValue && !isEmptyValue && value.Length < configurations.MinLength ||
            (configurations.MaxLength.HasValue && !isEmptyValue && value.Length > configurations.MaxLength))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.TextareaInvalidValueLength)
                .WithData("item", metadata.Name)
                .WithData("min", configurations.MinLength ?? 0)
                .WithData("max", configurations.MaxLength.HasValue ? configurations.MaxLength.Value : "∞");
        }

        return Task.CompletedTask;
    }

    public override Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return Task.FromResult<object>(new TextareaDynamicFieldTypeConfigurations());
    }
}