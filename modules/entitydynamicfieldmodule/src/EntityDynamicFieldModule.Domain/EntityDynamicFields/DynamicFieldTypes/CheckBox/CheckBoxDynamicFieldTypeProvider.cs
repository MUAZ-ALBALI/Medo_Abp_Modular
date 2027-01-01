using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.CheckBox;

public class CheckBoxDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    public static string TrueValue { get; set; } = true.ToString();
    public static string FalseValue { get; set; } = false.ToString();

    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            CheckBoxDynamicFieldTypeProviderKey.Name,
            CheckBoxDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(CheckBoxDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override async Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        //if (!metadata.IsRequired)
        //{
        //    throw new BusinessException(EntityDynamicFieldModuleErrorCodes.CheckBoxIsOptional)
        //        .WithData("item", metadata.Name);
        //}

        return;
    }

    public override async Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues)
    {
        var exist = dynamicFieldValues.DynamicFieldValues.TryGetValue(metadata.Code, out var _value);
        var value = _value?.ToString();
        var isEmptyValue = !exist || value.IsNullOrWhiteSpace();

        if (metadata.IsRequired && (isEmptyValue || !value.Equals(TrueValue, StringComparison.InvariantCultureIgnoreCase)))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        if (isEmptyValue)
            return;

        if (!value.Equals(TrueValue, StringComparison.InvariantCultureIgnoreCase) &&
            !value.Equals(FalseValue, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidDynamicFieldTypeValue)
                .WithData("item", metadata.Name);
        }

        return;
    }

    public override async Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return new CheckBoxDynamicFieldTypeConfigurations();
    }
}