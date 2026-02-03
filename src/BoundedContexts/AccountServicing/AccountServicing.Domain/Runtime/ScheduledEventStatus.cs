namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Status of a scheduled event.
/// </summary>
public enum ScheduledEventStatus
{
    /// <summary>
    /// Event is pending execution.
    /// </summary>
    Pending,

    /// <summary>
    /// Event has been executed.
    /// </summary>
    Executed,

    /// <summary>
    /// Event was skipped.
    /// </summary>
    Skipped,

    /// <summary>
    /// Event was cancelled.
    /// </summary>
    Cancelled
}
