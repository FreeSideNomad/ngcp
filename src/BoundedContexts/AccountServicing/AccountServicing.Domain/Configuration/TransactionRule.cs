namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a posting rule that specifies how a transaction affects a position.
/// This is the knowledge-level configuration that determines double-entry bookkeeping behavior.
/// </summary>
public sealed record TransactionRule
{
    /// <summary>
    /// The position type code that this rule affects.
    /// Must reference a valid PositionType within the same AccountType.
    /// </summary>
    public string PositionTypeCode { get; }

    /// <summary>
    /// Whether this rule creates a debit or credit entry.
    /// </summary>
    public TransactionRuleType RuleType { get; }

    /// <summary>
    /// Optional expression to calculate the amount for this entry.
    /// If null, uses the transaction amount directly.
    /// Expression can reference transaction properties and account context.
    /// Examples: "Amount", "Amount * Rate", "Principal * InterestRate / 365"
    /// </summary>
    public string? AmountExpression { get; }

    public TransactionRule(string positionTypeCode, TransactionRuleType ruleType, string? amountExpression = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(positionTypeCode, nameof(positionTypeCode));

        PositionTypeCode = positionTypeCode;
        RuleType = ruleType;
        AmountExpression = amountExpression;
    }
}
