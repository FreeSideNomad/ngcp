namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines how a transaction affects a position.
/// </summary>
public sealed record PositionRule
{
    public TransactionOperation Operation { get; init; }
    public string PositionTypeName { get; init; } = string.Empty;

    public PositionRule() { }

    public PositionRule(TransactionOperation operation, string positionTypeName)
    {
        Operation = operation;
        PositionTypeName = positionTypeName;
    }
}
