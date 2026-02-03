using NGCP.SharedKernel.Abstractions;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Represents a scheduled event occurrence on an account.
/// This is the operational-level instance of a ScheduleType.
/// Examples: Interest payment dates, fee billing dates, statement dates.
/// </summary>
public sealed class ScheduledEvent : IEntity
{
    /// <summary>
    /// Unique identifier for this scheduled event.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// The account this event belongs to.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <summary>
    /// Code of the schedule type from configuration.
    /// </summary>
    public string ScheduleTypeCode { get; private set; }

    /// <summary>
    /// The scheduled date for this event.
    /// </summary>
    public DateOnly ScheduledDate { get; private set; }

    /// <summary>
    /// Status of this scheduled event.
    /// </summary>
    public ScheduledEventStatus Status { get; private set; }

    /// <summary>
    /// The transaction that executed this event, if any.
    /// </summary>
    public Guid? ExecutedTransactionId { get; private set; }

    /// <summary>
    /// When this event was executed.
    /// </summary>
    public DateTimeOffset? ExecutedAt { get; private set; }

    /// <summary>
    /// Timestamp when this event was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private ScheduledEvent()
    {
        // For ORM/serialization
        ScheduleTypeCode = string.Empty;
    }

    internal ScheduledEvent(Guid accountId, string scheduleTypeCode, DateOnly scheduledDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scheduleTypeCode, nameof(scheduleTypeCode));

        Id = Guid.NewGuid();
        AccountId = accountId;
        ScheduleTypeCode = scheduleTypeCode;
        ScheduledDate = scheduledDate;
        Status = ScheduledEventStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Marks this event as executed by a transaction.
    /// </summary>
    internal void MarkAsExecuted(Guid transactionId)
    {
        if (Status != ScheduledEventStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Cannot execute a scheduled event with status {Status}");
        }

        Status = ScheduledEventStatus.Executed;
        ExecutedTransactionId = transactionId;
        ExecutedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Skips this scheduled event.
    /// </summary>
    internal void Skip()
    {
        if (Status != ScheduledEventStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Cannot skip a scheduled event with status {Status}");
        }

        Status = ScheduledEventStatus.Skipped;
    }

    /// <summary>
    /// Cancels this scheduled event.
    /// </summary>
    internal void Cancel()
    {
        if (Status is ScheduledEventStatus.Executed)
        {
            throw new InvalidOperationException(
                "Cannot cancel an executed scheduled event");
        }

        Status = ScheduledEventStatus.Cancelled;
    }
}
