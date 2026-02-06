namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Utility class for date-related calculations in expressions.
/// Methods are exposed to Flee expression evaluator.
/// </summary>
public static class DateUtility
{
    /// <summary>
    /// Returns the number of days in the year of the given date.
    /// Used for Actual/Actual day count convention.
    /// </summary>
    public static int DaysInYear(DateTime date)
    {
        return DateTime.IsLeapYear(date.Year) ? 366 : 365;
    }

    /// <summary>
    /// Returns the number of days in the year of the given date.
    /// Overload for DateOnly.
    /// </summary>
    public static int DaysInYear(DateOnly date)
    {
        return DateTime.IsLeapYear(date.Year) ? 366 : 365;
    }

    /// <summary>
    /// Returns the day count factor for 30/360 convention.
    /// In 30/360, each month is treated as having exactly 30 days.
    ///
    /// Logic (from CreditPlus VB6 FixedAccrualRule.cls):
    /// - Normal days: factor = 1
    /// - Last day of month:
    ///   - Day 28 (February non-leap): factor = 3 (counts 28, 29, 30)
    ///   - Day 29 (February leap year): factor = 2 (counts 29, 30)
    ///   - Day 31: factor = 0 (31st doesn't exist in 30/360)
    ///   - Day 30: factor = 1 (normal)
    /// </summary>
    public static int DayFactor30360(DateOnly valueDate)
    {
        var day = valueDate.Day;
        var nextDay = valueDate.AddDays(1);
        var isLastDayOfMonth = nextDay.Month != valueDate.Month;

        if (!isLastDayOfMonth)
        {
            return 1; // Normal day
        }

        // Last day of month - apply 30/360 adjustments
        return day switch
        {
            28 => 3,  // February 28 (non-leap): count as 28, 29, 30
            29 => 2,  // February 29 (leap year): count as 29, 30
            31 => 0,  // 31st doesn't exist in 30/360
            _ => 1    // Day 30 or other: normal
        };
    }

    /// <summary>
    /// Returns the day count factor for 30/360 convention.
    /// Overload for DateTime.
    /// </summary>
    public static int DayFactor30360(DateTime valueDate)
    {
        return DayFactor30360(DateOnly.FromDateTime(valueDate));
    }
}
