namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines how a transaction affects a position.
/// </summary>
public enum TransactionOperation
{
    /// <summary>
    /// Adds to the position amount.
    /// </summary>
    Credit,

    /// <summary>
    /// Subtracts from the position amount.
    /// </summary>
    Debit,

    /// <summary>
    /// Replaces the position amount.
    /// </summary>
    Set
}
