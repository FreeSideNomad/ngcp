namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A transaction on an account.
/// </summary>
public sealed class Transaction
{
    public decimal Amount { get; init; }
    public DateOnly ActionDate { get; init; }
    public DateOnly ValueDate { get; init; }
    public string TransactionType { get; init; }
    public bool SystemGenerated { get; init; }

    public Transaction(
        DateOnly actionDate,
        DateOnly valueDate,
        string transactionType,
        decimal amount,
        bool systemGenerated)
    {
        ActionDate = actionDate;
        ValueDate = valueDate;
        TransactionType = transactionType;
        Amount = amount;
        SystemGenerated = systemGenerated;
    }

    public ExternalTransaction ToExternalTransaction()
    {
        return new ExternalTransaction(TransactionType, Amount, ValueDate);
    }
}
