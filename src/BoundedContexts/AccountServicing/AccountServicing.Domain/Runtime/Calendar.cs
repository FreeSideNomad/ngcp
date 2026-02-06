namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A business calendar for date calculations.
/// </summary>
public sealed class Calendar : ICalendar
{
    public string Name { get; }
    public bool IsDefault { get; }
    public List<HolidayDate> Holidays { get; } = [];

    private Dictionary<DateOnly, HolidayDate>? _holidaysMap;

    public Calendar(string name, bool isDefault)
    {
        Name = name;
        IsDefault = isDefault;
    }

    public Calendar Add(string description, DateOnly value)
    {
        Holidays.Add(new HolidayDate(description, value));
        _holidaysMap = null; // Invalidate cache
        return this;
    }

    private Dictionary<DateOnly, HolidayDate> GetHolidaysMap()
    {
        _holidaysMap ??= Holidays.ToDictionary(h => h.Value, h => h);
        return _holidaysMap;
    }

    public bool IsBusinessDay(DateOnly value)
    {
        if (value.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            return false;
        }

        return !GetHolidaysMap().ContainsKey(value);
    }

    public DateOnly GetCalculatedBusinessDay(DateOnly value, BusinessDayCalculation adjustment)
    {
        if (adjustment == BusinessDayCalculation.AnyDay)
        {
            return value;
        }

        if (adjustment == BusinessDayCalculation.PreviousBusinessDay)
        {
            return GetPreviousBusinessDay(value);
        }

        if (adjustment == BusinessDayCalculation.NextBusinessDay)
        {
            return GetNextBusinessDay(value);
        }

        var previousBusinessDay = GetPreviousBusinessDay(value);
        var nextBusinessDay = GetNextBusinessDay(value);

        if (adjustment == BusinessDayCalculation.ClosestBusinessDayOrNext)
        {
            var daysToPrevious = value.DayNumber - previousBusinessDay.DayNumber;
            var daysToNext = nextBusinessDay.DayNumber - value.DayNumber;

            if (daysToPrevious > daysToNext)
            {
                return nextBusinessDay;
            }

            if (daysToPrevious < daysToNext)
            {
                return previousBusinessDay;
            }

            return nextBusinessDay;
        }

        // NextBusinessDayThisMonthOrPrevious
        if (nextBusinessDay.Month == value.Month)
        {
            return nextBusinessDay;
        }

        return previousBusinessDay;
    }

    public DateOnly GetPreviousBusinessDay(DateOnly value)
    {
        while (!IsBusinessDay(value))
        {
            value = value.AddDays(-1);
        }

        return value;
    }

    public DateOnly GetNextBusinessDay(DateOnly value)
    {
        while (!IsBusinessDay(value))
        {
            value = value.AddDays(1);
        }

        return value;
    }
}
