namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a type of transaction that can be executed on an account.
/// Contains posting rules that determine how the transaction affects positions.
/// This is the knowledge-level configuration for transaction behavior.
/// </summary>
public sealed record TransactionType
{
    /// <summary>
    /// Unique code identifying this transaction type within the account type.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Human-readable name for the transaction type.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Business category of this transaction.
    /// </summary>
    public TransactionCategory Category { get; }

    /// <summary>
    /// Posting rules that define how this transaction affects positions.
    /// Must contain balanced debit/credit entries for double-entry accounting.
    /// </summary>
    public IReadOnlyList<TransactionRule> Rules { get; }

    public TransactionType(string code, string name, TransactionCategory category, IEnumerable<TransactionRule> rules)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        ArgumentNullException.ThrowIfNull(rules, nameof(rules));

        var rulesList = rules.ToList();
        if (rulesList.Count == 0)
        {
            throw new ArgumentException("Transaction type must have at least one rule.", nameof(rules));
        }

        Code = code;
        Name = name;
        Category = category;
        Rules = rulesList.AsReadOnly();
    }
}
