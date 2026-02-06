namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A trace record for a transaction with position snapshots.
/// </summary>
public sealed class TransactionTrace
{
    public Transaction Transaction { get; }
    public Dictionary<string, decimal> Positions { get; }

    public TransactionTrace(Transaction transaction, Dictionary<string, decimal> positions)
    {
        Transaction = transaction;
        Positions = positions;
    }

    public override string ToString()
    {
        var positionsStr = string.Join(", ", Positions.Select(p => $"{p.Key}={p.Value}"));
        return $"{Transaction.ValueDate} {Transaction.TransactionType} {Transaction.Amount} [{positionsStr}]";
    }
}
