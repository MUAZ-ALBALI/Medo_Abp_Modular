namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TimePicker;

public enum TimeDimension
{
    Date = 0,

    /// <example>
    /// 2024-08-21T12:55:20.132Z
    /// </example>
    DateTime = 1,

    /// <example>
    /// 2024-08-01
    /// </example>
    Month = 2,

    /// <example>
    /// 12:55:20.132
    /// </example>
    Time = 3,
}