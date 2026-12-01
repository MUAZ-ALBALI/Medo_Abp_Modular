using System;

namespace BaseModule.Helpers;

public static class DateTimeExtensions
{
    /// <summary>
    /// in case 5 return 10, 11, 12, 13,14 as 10  and 15, 16, 17, 18,19 as 15
    /// </summary>
    public static DateTime ToNearestFloorMinute(this DateTime dateTime, int MinuteInterval)
    {
        return new DateTime(
                    year: dateTime.Year,
                    month: dateTime.Month,
                    day: dateTime.Day,
                    hour: dateTime.Hour,
                    minute: MinuteInterval * (int)Math.Floor(dateTime.Minute / (decimal)MinuteInterval),
                    second: 0);
    }
}
