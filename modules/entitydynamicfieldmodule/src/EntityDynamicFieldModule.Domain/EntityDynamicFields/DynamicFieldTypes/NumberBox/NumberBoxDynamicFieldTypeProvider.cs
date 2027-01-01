using System;
using System.Globalization;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.NumberBox;

public class NumberBoxDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            NumberBoxDynamicFieldTypeProviderKey.Name,
            NumberBoxDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(NumberBoxDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override async Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        var configurations = GetConfigurations<NumberBoxDynamicFieldTypeConfigurations>(metadata);

        if (configurations.MinValue.HasValue && configurations.MaxValue.HasValue &&
            configurations.MinValue > configurations.MaxValue)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.NumberBoxInvalidMaxValue)
                .WithData("item", metadata.Name);
        }

        return;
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

        if (!decimal.TryParse(value, CultureInfo.InvariantCulture, out var numericValue))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.NumberBoxInvalidNumericValue)
                .WithData("item", metadata.Name);
        }

        var configurations = GetConfigurations<NumberBoxDynamicFieldTypeConfigurations>(metadata);

        int decimalPlaces = BitConverter.GetBytes(decimal.GetBits(numericValue)[3])[2];

        if (configurations.DecimalPlaces < decimalPlaces ||
            configurations.MinValue.HasValue && numericValue < configurations.MinValue ||
            (configurations.MaxValue.HasValue && numericValue > configurations.MaxValue))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.NumberBoxInvalidValue)
                .WithData("item", metadata.Name)
                .WithData("decimalPlaces", configurations.DecimalPlaces)
                .WithData("min", configurations.MinValue.HasValue ? configurations.MinValue.Value : "-∞")
                .WithData("max", configurations.MaxValue.HasValue ? configurations.MaxValue.Value : "∞");
        }

        return;
    }

    public override async Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return new NumberBoxDynamicFieldTypeConfigurations();
    }
}
