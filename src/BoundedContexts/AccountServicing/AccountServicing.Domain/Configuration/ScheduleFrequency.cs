namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines the frequency at which scheduled events occur.
/// </summary>
public enum ScheduleFrequency
{
    /// <summary>
    /// Every business day.
    /// </summary>
    Daily,

    /// <summary>
    /// Once per week.
    /// </summary>
    Weekly,

    /// <summary>
    /// Once per month.
    /// </summary>
    Monthly,

    /// <summary>
    /// Once per quarter (every 3 months).
    /// </summary>
    Quarterly,

    /// <summary>
    /// Twice per year (every 6 months).
    /// </summary>
    SemiAnnually,

    /// <summary>
    /// Once per year.
    /// </summary>
    Annually,

    /// <summary>
    /// On the last day of each month.
    /// </summary>
    EndOfMonth
}
