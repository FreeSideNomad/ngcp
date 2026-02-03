namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Indicates whether a transaction entry is a debit or credit.
/// </summary>
public enum EntryType
{
    /// <summary>
    /// Increases an asset/expense position or decreases a liability/equity/revenue position.
    /// </summary>
    Debit,

    /// <summary>
    /// Decreases an asset/expense position or increases a liability/equity/revenue position.
    /// </summary>
    Credit
}
