namespace NGCP.SharedKernel.Primitives;

/// <summary>
/// Represents a date range with start and end dates.
/// </summary>
public readonly record struct DateRange
{
    public DateOnly Start { get; }
    public DateOnly End { get; }

    public DateRange(DateOnly start, DateOnly end)
    {
        if (end < start)
            throw new ArgumentException("End date cannot be before start date", nameof(end));

        Start = start;
        End = end;
    }

    /// <summary>
    /// Creates a date range from start to end (inclusive).
    /// </summary>
    public static DateRange Create(DateOnly start, DateOnly end) => new(start, end);

    /// <summary>
    /// Creates a date range for a single day.
    /// </summary>
    public static DateRange SingleDay(DateOnly date) => new(date, date);

    /// <summary>
    /// Creates a date range for a calendar month.
    /// </summary>
    public static DateRange ForMonth(int year, int month)
    {
        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        return new DateRange(start, end);
    }

    /// <summary>
    /// Creates a date range for a calendar year.
    /// </summary>
    public static DateRange ForYear(int year)
    {
        var start = new DateOnly(year, 1, 1);
        var end = new DateOnly(year, 12, 31);
        return new DateRange(start, end);
    }

    /// <summary>
    /// Number of days in the range (inclusive).
    /// </summary>
    public int Days => End.DayNumber - Start.DayNumber + 1;

    /// <summary>
    /// Checks if a date falls within this range (inclusive).
    /// </summary>
    public bool Contains(DateOnly date) => date >= Start && date <= End;

    /// <summary>
    /// Checks if this range overlaps with another range.
    /// </summary>
    public bool Overlaps(DateRange other) =>
        Start <= other.End && End >= other.Start;

    /// <summary>
    /// Returns the intersection of two ranges, or null if they don't overlap.
    /// </summary>
    public DateRange? Intersect(DateRange other)
    {
        if (!Overlaps(other))
            return null;

        var start = Start > other.Start ? Start : other.Start;
        var end = End < other.End ? End : other.End;
        return new DateRange(start, end);
    }

    /// <summary>
    /// Extends the range to include the specified date.
    /// </summary>
    public DateRange ExtendTo(DateOnly date)
    {
        var newStart = date < Start ? date : Start;
        var newEnd = date > End ? date : End;
        return new DateRange(newStart, newEnd);
    }

    public override string ToString() => $"{Start:yyyy-MM-dd} to {End:yyyy-MM-dd}";
}
