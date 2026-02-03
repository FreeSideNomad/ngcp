namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a transaction that should be executed as part of a schedule.
/// </summary>
public sealed record ScheduledTransactionType
{
    /// <summary>
    /// The transaction type code to execute.
    /// Must reference a valid TransactionType within the same AccountType.
    /// </summary>
    public string TransactionTypeCode { get; }

    /// <summary>
    /// Day offset from the schedule date.
    /// Positive values are days after, negative values are days before.
    /// </summary>
    public int DayOffset { get; }

    /// <summary>
    /// Optional expression that determines if this transaction should execute.
    /// When null, the transaction always executes on the scheduled date.
    /// Expression should evaluate to a boolean.
    /// Examples: "Balance > 0", "IsMatured == false"
    /// </summary>
    public string? Condition { get; }

    public ScheduledTransactionType(string transactionTypeCode, int dayOffset = 0, string? condition = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionTypeCode, nameof(transactionTypeCode));

        TransactionTypeCode = transactionTypeCode;
        DayOffset = dayOffset;
        Condition = condition;
    }
}
