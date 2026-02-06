namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines how a schedule terminates.
/// </summary>
public enum ScheduleEndType
{
    /// <summary>
    /// Schedule has no end date.
    /// </summary>
    NoEnd,

    /// <summary>
    /// Schedule ends after a number of repeats.
    /// </summary>
    EndRepeats,

    /// <summary>
    /// Schedule ends on a specific date.
    /// </summary>
    EndDate
}
