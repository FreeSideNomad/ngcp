namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Represents a difference between original and new transactions.
/// </summary>
public sealed class TransactionDifference
{
    public DateOnly ValueDate { get; init; }
    public string TransactionType { get; init; }
    public decimal Amount { get; init; }
    public List<Transaction> Original { get; init; } = [];
    public List<Transaction> New { get; init; } = [];

    public TransactionDifference(
        DateOnly valueDate,
        string transactionType,
        decimal amount,
        List<Transaction>? original = null,
        List<Transaction>? newTransactions = null)
    {
        ValueDate = valueDate;
        TransactionType = transactionType;
        Amount = amount;
        Original = original ?? [];
        New = newTransactions ?? [];
    }
}
