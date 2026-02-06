namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a transaction that is triggered by another transaction.
/// </summary>
public sealed record TriggeredTransaction
{
    public string TriggerTransactionTypeName { get; init; }
    public string GeneratedTransactionType { get; init; }
    public string AmountExpression { get; init; }

    public TriggeredTransaction(
        string triggerTransactionTypeName,
        string generatedTransactionType,
        string amountExpression)
    {
        TriggerTransactionTypeName = triggerTransactionTypeName;
        GeneratedTransactionType = generatedTransactionType;
        AmountExpression = amountExpression;
    }
}
