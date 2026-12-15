using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TextBox;

public class TextBoxDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency, IDynamicFieldTypeProvider
{
    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            TextBoxDynamicFieldTypeProviderKey.Name,
            TextBoxDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(TextBoxDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        var configurations = GetConfigurations<TextBoxDynamicFieldTypeConfigurations>(metadata);

        if (configurations.MinLength > configurations.MaxLength)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.TextBoxInvalidMaxLength)
                .WithData("item", metadata.Name);
        }

        if (!configurations.RegexPattern.IsNullOrWhiteSpace())
        {
            try
            {
                _ = Regex.Match(string.Empty, configurations.RegexPattern!);
            }
            catch
            {
                throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidRegexPattern)
                    .WithData("item", metadata.Name);
            }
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

        var configurations = GetConfigurations<TextBoxDynamicFieldTypeConfigurations>(metadata);

        if (value.Length < configurations.MinLength || value.Length > configurations.MaxLength)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.TextBoxInvalidValueLength)
                .WithData("item", metadata.Name)
                .WithData("min", configurations.MinLength)
                .WithData("max", configurations.MaxLength);
        }

        if (!configurations.RegexPattern.IsNullOrWhiteSpace() &&
            !Regex.IsMatch(value!, configurations.RegexPattern!))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidDynamicFieldTypeValue)
                .WithData("item", metadata.Name);
        }

        return Task.CompletedTask;
    }

    public override Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return Task.FromResult<object>(new TextBoxDynamicFieldTypeConfigurations());
    }
}