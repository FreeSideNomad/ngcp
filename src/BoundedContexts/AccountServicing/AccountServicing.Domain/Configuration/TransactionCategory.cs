namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Categorizes transaction types by their business purpose.
/// </summary>
public enum TransactionCategory
{
    /// <summary>
    /// Funds added to the account (e.g., cash deposit, transfer in).
    /// </summary>
    Deposit,

    /// <summary>
    /// Funds removed from the account (e.g., cash withdrawal, transfer out).
    /// </summary>
    Withdrawal,

    /// <summary>
    /// Interest-related transactions (e.g., accrual, capitalization, payment).
    /// </summary>
    Interest,

    /// <summary>
    /// Fee-related transactions (e.g., service fees, penalty fees).
    /// </summary>
    Fee,

    /// <summary>
    /// Corrections or manual adjustments to positions.
    /// </summary>
    Adjustment
}
