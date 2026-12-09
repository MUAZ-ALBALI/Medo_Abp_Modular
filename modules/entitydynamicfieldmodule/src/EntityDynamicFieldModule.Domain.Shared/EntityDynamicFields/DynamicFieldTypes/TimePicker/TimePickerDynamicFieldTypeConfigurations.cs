namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TimePicker;

public class TimePickerDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    public TimeDimension TimeDimension { get; set; }

    //TODO: configur following in Html
    /// <summary>
    /// If true, the value represents a time range (including start and end times).
    /// Example for a single time: 2024-08-21T12:55:20.132Z.
    /// Example for a ranged time: 2024-08-21T12:55:20.132Z;2024-08-22T12:55:20.132Z.
    /// </summary>
    //public bool IsTimeRange { get; set; }
}