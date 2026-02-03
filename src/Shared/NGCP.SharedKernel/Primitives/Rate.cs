namespace NGCP.SharedKernel.Primitives;

/// <summary>
/// Represents an interest or fee rate with a day count convention.
/// </summary>
public readonly record struct Rate : IComparable<Rate>
{
    /// <summary>
    /// The annual rate as a percentage (e.g., 5.5 means 5.5% per annum).
    /// </summary>
    public Percentage AnnualRate { get; }

    /// <summary>
    /// The day count convention for calculating daily accruals.
    /// </summary>
    public DayCountConvention DayCount { get; }

    public Rate(Percentage annualRate, DayCountConvention dayCount = DayCountConvention.Actual365)
    {
        AnnualRate = annualRate;
        DayCount = dayCount;
    }

    public Rate(decimal annualRatePercent, DayCountConvention dayCount = DayCountConvention.Actual365)
        : this(new Percentage(annualRatePercent), dayCount)
    {
    }

    public static Rate Zero => new(Percentage.Zero);

    /// <summary>
    /// Calculates the daily rate factor.
    /// </summary>
    public decimal DailyFactor => AnnualRate.ToFraction() / GetDaysInYear();

    /// <summary>
    /// Calculates accrued amount for the given principal and number of days.
    /// </summary>
    public decimal CalculateAccrual(decimal principal, int days)
    {
        return principal * AnnualRate.ToFraction() * days / GetDaysInYear();
    }

    /// <summary>
    /// Calculates accrued amount for the given principal and date range.
    /// </summary>
    public decimal CalculateAccrual(decimal principal, DateRange period)
    {
        var days = GetDayCount(period);
        return principal * AnnualRate.ToFraction() * days / GetDaysInYear();
    }

    private int GetDaysInYear() => DayCount switch
    {
        DayCountConvention.Actual360 => 360,
        DayCountConvention.Actual365 => 365,
        DayCountConvention.Thirty360 => 360,
        DayCountConvention.ActualActual => 365, // Simplified
        _ => 365
    };

    private int GetDayCount(DateRange period) => DayCount switch
    {
        DayCountConvention.Thirty360 => Calculate30360Days(period.Start, period.End),
        _ => period.Days
    };

    private static int Calculate30360Days(DateOnly start, DateOnly end)
    {
        var d1 = Math.Min(start.Day, 30);
        var d2 = start.Day == 31 ? Math.Min(end.Day, 30) : end.Day;

        return 360 * (end.Year - start.Year)
             + 30 * (end.Month - start.Month)
             + (d2 - d1);
    }

    public int CompareTo(Rate other) => AnnualRate.CompareTo(other.AnnualRate);

    public static bool operator <(Rate left, Rate right) => left.AnnualRate < right.AnnualRate;
    public static bool operator >(Rate left, Rate right) => left.AnnualRate > right.AnnualRate;
    public static bool operator <=(Rate left, Rate right) => left.AnnualRate <= right.AnnualRate;
    public static bool operator >=(Rate left, Rate right) => left.AnnualRate >= right.AnnualRate;

    public override string ToString() => $"{AnnualRate} ({DayCount})";
}

/// <summary>
/// Day count conventions for interest calculations.
/// </summary>
public enum DayCountConvention
{
    /// <summary>Actual days / 360 (common for money market)</summary>
    Actual360,

    /// <summary>Actual days / 365 (common for bonds)</summary>
    Actual365,

    /// <summary>30 days per month / 360 (common for corporate bonds)</summary>
    Thirty360,

    /// <summary>Actual days / actual days in year (common for government bonds)</summary>
    ActualActual
}
