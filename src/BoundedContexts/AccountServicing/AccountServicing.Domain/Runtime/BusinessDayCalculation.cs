namespace AccountServicing.Domain.Runtime;

/// <summary>
/// How to calculate business days.
/// </summary>
public enum BusinessDayCalculation
{
    /// <summary>
    /// Use any day, no adjustment.
    /// </summary>
    AnyDay,

    /// <summary>
    /// Move to previous business day.
    /// </summary>
    PreviousBusinessDay,

    /// <summary>
    /// Move to next business day.
    /// </summary>
    NextBusinessDay,

    /// <summary>
    /// Move to closest business day, or next if equidistant.
    /// </summary>
    ClosestBusinessDayOrNext,

    /// <summary>
    /// Move to next business day if in same month, otherwise previous.
    /// </summary>
    NextBusinessDayThisMonthOrPrevious
}
