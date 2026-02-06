namespace AccountServicing.Domain.Configuration;

/// <summary>
/// When during the day a scheduled transaction is processed.
/// </summary>
public enum ScheduledTransactionTiming
{
    /// <summary>
    /// Process at the start of the day.
    /// </summary>
    StartOfDay,

    /// <summary>
    /// Process at the end of the day.
    /// </summary>
    EndOfDay
}
