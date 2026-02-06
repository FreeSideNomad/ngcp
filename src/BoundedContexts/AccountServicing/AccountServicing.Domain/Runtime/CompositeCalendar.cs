namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A composite calendar that merges multiple calendars.
/// A day is a business day only if ALL calendars consider it a business day (AND logic).
/// A day is a holiday if ANY calendar considers it a holiday (OR logic).
/// </summary>
public sealed class CompositeCalendar : ICalendar
{
    private readonly List<ICalendar> _calendars;

    /// <summary>
    /// Creates a composite calendar from multiple calendars.
    /// </summary>
    /// <param name="calendars">The calendars to merge.</param>
    /// <exception cref="ArgumentException">Thrown when no calendars are provided.</exception>
    public CompositeCalendar(IEnumerable<ICalendar> calendars)
    {
        _calendars = calendars.ToList();
        if (_calendars.Count == 0)
        {
            throw new ArgumentException("At least one calendar is required", nameof(calendars));
        }
    }

    /// <summary>
    /// Creates a composite calendar from multiple calendars.
    /// </summary>
    /// <param name="calendars">The calendars to merge.</param>
    public CompositeCalendar(params ICalendar[] calendars)
        : this((IEnumerable<ICalendar>)calendars)
    {
    }

    /// <summary>
    /// Determines if the given date is a business day in ALL calendars.
    /// </summary>
    public bool IsBusinessDay(DateOnly value)
    {
        // AND logic: working day only if ALL calendars say it's working
        return _calendars.All(c => c.IsBusinessDay(value));
    }

    /// <summary>
    /// Gets the next business day that is valid in ALL calendars.
    /// </summary>
    public DateOnly GetNextBusinessDay(DateOnly value)
    {
        while (!IsBusinessDay(value))
        {
            value = value.AddDays(1);
        }

        return value;
    }

    /// <summary>
    /// Gets the previous business day that is valid in ALL calendars.
    /// </summary>
    public DateOnly GetPreviousBusinessDay(DateOnly value)
    {
        while (!IsBusinessDay(value))
        {
            value = value.AddDays(-1);
        }

        return value;
    }

    /// <summary>
    /// Gets the calculated business day based on the adjustment type,
    /// considering all calendars in the composite.
    /// </summary>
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

        // NextBusinessDayThisMonthOrPrevious (Modified Following)
        if (nextBusinessDay.Month == value.Month)
        {
            return nextBusinessDay;
        }

        return previousBusinessDay;
    }
}
