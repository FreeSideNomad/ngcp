using AccountServicing.Domain.Configuration;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Account-level scheduled transaction instance that allows per-account overrides.
/// </summary>
public sealed class AccountScheduledTransaction
{
    /// <summary>
    /// Reference to the configuration scheduled transaction name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Runtime schedule reference.
    /// </summary>
    public string ScheduleName { get; init; } = string.Empty;

    /// <summary>
    /// When during the day the transaction is processed.
    /// </summary>
    public ScheduledTransactionTiming Timing { get; init; }

    /// <summary>
    /// Transaction type to generate.
    /// </summary>
    public string GeneratedTransactionType { get; init; } = string.Empty;

    /// <summary>
    /// Expression for amount calculation (references positions, properties, rates).
    /// </summary>
    public string AmountExpression { get; init; } = string.Empty;

    /// <summary>
    /// Account-level override for start date.
    /// </summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// Account-level override for end date.
    /// </summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// Enable/disable this scheduled transaction for this account.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Boolean expression that must evaluate to true for the transaction to fire.
    /// Example: "Principal >= -0.5" means only fire when Principal is at least -0.5.
    /// If null or empty, the transaction always fires (when schedule is due).
    /// </summary>
    public string? ConditionExpression { get; set; }
}
