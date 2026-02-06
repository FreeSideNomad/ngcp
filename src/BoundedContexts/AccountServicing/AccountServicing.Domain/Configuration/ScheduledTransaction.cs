namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a transaction that is generated on a schedule.
/// </summary>
public sealed record ScheduledTransaction
{
    public string Name { get; init; } = string.Empty;
    public string ScheduleName { get; init; } = string.Empty;
    public ScheduledTransactionTiming Timing { get; init; }
    public string GeneratedTransactionType { get; init; } = string.Empty;
    public string AmountExpression { get; init; } = string.Empty;

    public ScheduledTransaction() { }

    public ScheduledTransaction(
        string name,
        string scheduleName,
        ScheduledTransactionTiming timing,
        string generatedTransactionType,
        string amountExpression)
    {
        Name = name;
        ScheduleName = scheduleName;
        Timing = timing;
        GeneratedTransactionType = generatedTransactionType;
        AmountExpression = amountExpression;
    }
}
