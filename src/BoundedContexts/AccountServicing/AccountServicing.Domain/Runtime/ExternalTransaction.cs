namespace AccountServicing.Domain.Runtime;

/// <summary>
/// An external transaction to be applied to an account.
/// </summary>
public sealed record ExternalTransaction
{
    public string TransactionTypeName { get; init; }
    public decimal Amount { get; init; }
    public DateOnly ValueDate { get; init; }

    public ExternalTransaction(string transactionTypeName, decimal amount, DateOnly valueDate)
    {
        TransactionTypeName = transactionTypeName;
        Amount = amount;
        ValueDate = valueDate;
    }
}
