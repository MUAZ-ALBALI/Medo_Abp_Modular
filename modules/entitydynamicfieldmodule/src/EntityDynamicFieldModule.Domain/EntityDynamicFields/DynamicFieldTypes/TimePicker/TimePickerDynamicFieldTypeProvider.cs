using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TimePicker;

public class TimePickerDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    private readonly IClock _clock;
    public TimePickerDynamicFieldTypeProvider(IClock clock)
    {
        _clock = clock;
    }

    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            TimePickerDynamicFieldTypeProviderKey.Name,
            TimePickerDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(TimePickerDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override async Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        var configurations = GetConfigurations<TimePickerDynamicFieldTypeConfigurations>(metadata);

        if (!Enum.IsDefined(configurations.TimeDimension))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.TimePickerInvalidTimeDimension)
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

        var configurations = GetConfigurations<TimePickerDynamicFieldTypeConfigurations>(metadata);

        if (!DateTime.TryParse(value, out var dateTimeValue))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.TimePickerInvalidDateTime)
                .WithData("item", metadata.Name);
        }

        //store value in corrcet formate
        dynamicFieldValues.DynamicFieldValues[metadata.Code] = FormatValue(dateTimeValue, configurations.TimeDimension);

        return;
    }

    public override async Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return new TimePickerDynamicFieldTypeConfigurations();
    }

    private static string FormatValue(DateTime value, TimeDimension dimension)
    {
        return dimension switch
        {
            TimeDimension.Date =>
                value.ToString("yyyy-MM-dd"),
            TimeDimension.DateTime =>
                value.ToString("yyyy-MM-ddTHH:mm"),
            TimeDimension.Month =>
                value.ToString("yyyy-MM"),
            TimeDimension.Time =>
                value.ToString("HH:mm"),
            _ => value.ToString()
        };
    }
}