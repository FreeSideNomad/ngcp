using AccountServicing.Domain.Configuration;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A position (balance container) on an account.
/// </summary>
public sealed class Position
{
    public decimal Amount { get; set; }

    public Position()
    {
        Amount = 0m;
    }

    public void ApplyOperation(TransactionOperation operation, decimal amount)
    {
        // VB6 CreditPlus: Debit (1) = Add, Credit (2) = Subtract
        Amount = operation switch
        {
            TransactionOperation.Debit => Amount + amount,
            TransactionOperation.Credit => Amount - amount,
            TransactionOperation.Set => amount,
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };
    }

    public Position Copy()
    {
        return new Position { Amount = Amount };
    }
}
