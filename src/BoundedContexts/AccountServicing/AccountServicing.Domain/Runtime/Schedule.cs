using AccountServicing.Domain.Configuration;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A schedule instance on an account.
/// </summary>
public sealed class Schedule
{
    public DateOnly StartDate { get; init; }
    public ScheduleEndType EndType { get; init; }
    public ScheduleFrequency Frequency { get; init; }
    public int Interval { get; init; }
    public BusinessDayAdjustment Adjustment { get; init; }
    public DateOnly? EndDate { get; set; }
    public int NumberOfRepeats { get; set; }
    public int? DayOfMonth { get; init; }
    public List<DateOnly> IncludeDates { get; init; } = [];
    public List<DateOnly> ExcludeDates { get; init; } = [];

    private Dictionary<DateOnly, DateOnly>? _cachedDates;
    private ICalendar? _calendar;

    /// <summary>
    /// The calendar used for business day adjustments.
    /// Setting this property clears the cached dates.
    /// </summary>
    public ICalendar? Calendar
    {
        get => _calendar;
        set
        {
            _calendar = value;
            _cachedDates = null; // Invalidate cache when calendar changes
        }
    }

    public Schedule(
        DateOnly startDate,
        ScheduleEndType endType,
        ScheduleFrequency frequency,
        int interval = 0,
        BusinessDayAdjustment adjustment = BusinessDayAdjustment.NoAdjustment,
        DateOnly? endDate = null,
        int numberOfRepeats = 0,
        int? dayOfMonth = null)
    {
        StartDate = startDate;
        EndType = endType;
        Frequency = frequency;
        Interval = interval;
        Adjustment = adjustment;
        EndDate = endDate;
        NumberOfRepeats = numberOfRepeats;
        DayOfMonth = dayOfMonth;
    }

    private bool IsSimpleDailySchedule()
    {
        return Frequency == ScheduleFrequency.Daily
            && Interval == 1
            && Adjustment == BusinessDayAdjustment.NoAdjustment;
    }

    private DateOnly LastDate() => StartDate.AddYears(50);

    public bool IsDue(DateOnly testDate)
    {
        // Always check IncludeDates first - they can be outside the normal schedule range
        if (IncludeDates.Contains(testDate) && !ExcludeDates.Contains(testDate))
        {
            return true;
        }

        // Check ExcludeDates
        if (ExcludeDates.Contains(testDate))
        {
            return false;
        }

        if (IsSimpleDailySchedule())
        {
            if (EndType == ScheduleEndType.NoEnd)
            {
                return testDate >= StartDate;
            }

            if (EndType == ScheduleEndType.EndDate && EndDate.HasValue)
            {
                return testDate >= StartDate && testDate <= EndDate.Value;
            }
        }

        if (_cachedDates == null)
        {
            _cachedDates = GetAllDates(LastDate()).ToDictionary(d => d, d => d);
        }

        return _cachedDates.ContainsKey(testDate);
    }

    public IEnumerable<DateOnly> GetAllDates(DateOnly toDate)
    {
        if (_cachedDates != null)
        {
            return _cachedDates.Keys;
        }

        var dates = new List<DateOnly>();
        var repeats = 1;
        var iterator = StartDate;
        var adjustedDate = GetAdjusted(iterator);

        while (!IsCompleted(repeats, adjustedDate, toDate))
        {
            dates.Add(adjustedDate);
            iterator = GetNext(repeats);
            adjustedDate = GetAdjusted(iterator);
            repeats++;
        }

        foreach (var includeDate in IncludeDates)
        {
            if (!dates.Contains(includeDate))
            {
                dates.Add(includeDate);
            }
        }

        dates = dates.Where(d => !ExcludeDates.Contains(d)).ToList();

        _cachedDates = dates.ToDictionary(d => d, d => d);

        return dates;
    }

    private DateOnly GetNext(int repeats)
    {
        if (Frequency == ScheduleFrequency.Daily)
        {
            return StartDate.AddDays(Interval * repeats);
        }

        if (Frequency == ScheduleFrequency.Yearly)
        {
            // Yearly frequency - add years
            return StartDate.AddYears(Interval * repeats);
        }

        // Monthly frequency
        var targetDate = StartDate.AddMonths(Interval * repeats);

        // If DayOfMonth is specified, use it instead of the start date's day
        if (DayOfMonth.HasValue)
        {
            var targetDay = DayOfMonth.Value;
            var daysInMonth = DateTime.DaysInMonth(targetDate.Year, targetDate.Month);

            // If target day exceeds days in month, use last day of month
            if (targetDay > daysInMonth)
            {
                targetDay = daysInMonth;
            }

            return new DateOnly(targetDate.Year, targetDate.Month, targetDay);
        }

        return targetDate;
    }

    private bool IsCompleted(int repeats, DateOnly testDate, DateOnly lastDate)
    {
        if (testDate > lastDate)
        {
            return true;
        }

        if (EndType == ScheduleEndType.EndDate && EndDate.HasValue && testDate > EndDate.Value)
        {
            return true;
        }

        if (EndType == ScheduleEndType.NoEnd)
        {
            return false;
        }

        return EndType == ScheduleEndType.EndRepeats && repeats > NumberOfRepeats;
    }

    private DateOnly GetAdjusted(DateOnly testDate)
    {
        if (Adjustment == BusinessDayAdjustment.NoAdjustment || _calendar == null)
        {
            return testDate;
        }

        var calculation = Adjustment switch
        {
            BusinessDayAdjustment.NextWorkingDay => BusinessDayCalculation.NextBusinessDay,
            BusinessDayAdjustment.PreviousWorkingDay => BusinessDayCalculation.PreviousBusinessDay,
            BusinessDayAdjustment.ClosestWorkingDay => BusinessDayCalculation.ClosestBusinessDayOrNext,
            BusinessDayAdjustment.ModifiedFollowing => BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious,
            _ => BusinessDayCalculation.AnyDay
        };

        return _calendar.GetCalculatedBusinessDay(testDate, calculation);
    }
}
