namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Specifies whether a transaction rule creates a debit or credit entry.
/// </summary>
public enum TransactionRuleType
{
    /// <summary>
    /// Increases asset/expense accounts, decreases liability/equity/revenue accounts.
    /// </summary>
    Debit,

    /// <summary>
    /// Decreases asset/expense accounts, increases liability/equity/revenue accounts.
    /// </summary>
    Credit
}
