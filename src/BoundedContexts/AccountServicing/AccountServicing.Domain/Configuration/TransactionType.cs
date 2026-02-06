namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a type of transaction that can be performed on an account.
/// </summary>
public sealed class TransactionType
{
    public string Name { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public List<PositionRule> PositionRules { get; init; } = [];
    public bool MaximumPrecision { get; init; }

    /// <summary>
    /// Sequence number for ordering transaction execution within a day.
    /// Lower numbers execute first. Typical ranges:
    /// 0-100: Drawdowns, 100-199: Instalments, 200-999999: Manual transactions,
    /// 1000000+: Processing rules (accruals).
    /// </summary>
    public int SequenceNumber { get; init; }

    public TransactionType() { }

    public TransactionType(string name, string label, bool maximumPrecision = false, int sequenceNumber = 0)
    {
        Name = name;
        Label = label;
        MaximumPrecision = maximumPrecision;
        SequenceNumber = sequenceNumber;
    }

    public TransactionType AddPositionRule(TransactionOperation operation, PositionType positionType)
    {
        PositionRules.Add(new PositionRule(operation, positionType.Name));
        return this;
    }
}
