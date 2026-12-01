using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.ColorPicker;

public partial class ColorPickerDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            ColorPickerDynamicFieldTypeProviderKey.Name,
            ColorPickerDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(ColorPickerDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        var configurations = GetConfigurations<ColorPickerDynamicFieldTypeConfigurations>(metadata);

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
        var configurations = GetConfigurations<ColorPickerDynamicFieldTypeConfigurations>(metadata);

        if (metadata.IsRequired && isEmptyValue)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        if (isEmptyValue)
        {
            return Task.CompletedTask;
        }

        if (!HexRegex().IsMatch(value))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.ColorPickerInvalidHexValue)
                .WithData("item", metadata.Name);
        }

        if (!configurations.RegexPattern.IsNullOrWhiteSpace() && !Regex.IsMatch(value!, configurations.RegexPattern!))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidDynamicFieldTypeValue)
                .WithData("item", metadata.Name);
        }

        return Task.CompletedTask;
    }

    public override Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return Task.FromResult<object>(new ColorPickerDynamicFieldTypeConfigurations());
    }

    [GeneratedRegex("^#(?:[0-9a-fA-F]{3,4}){1,2}$")]
    private static partial Regex HexRegex();
}