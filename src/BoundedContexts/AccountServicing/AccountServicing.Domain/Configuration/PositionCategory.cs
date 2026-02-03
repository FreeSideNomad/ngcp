namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Categorizes positions according to standard accounting classifications.
/// </summary>
public enum PositionCategory
{
    /// <summary>
    /// Resources owned by the entity (e.g., loan principal receivable).
    /// </summary>
    Asset,

    /// <summary>
    /// Obligations owed by the entity (e.g., deposit balance).
    /// </summary>
    Liability,

    /// <summary>
    /// Owner's residual interest in assets after deducting liabilities.
    /// </summary>
    Equity,

    /// <summary>
    /// Income earned (e.g., interest income, fee income).
    /// </summary>
    Revenue,

    /// <summary>
    /// Costs incurred (e.g., interest expense).
    /// </summary>
    Expense
}
