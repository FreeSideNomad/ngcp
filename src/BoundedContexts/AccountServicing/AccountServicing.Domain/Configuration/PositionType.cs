namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a type of position that can exist on an account.
/// Positions are containers that accumulate the effects of transactions.
/// Examples: Principal, Interest Accrued, Interest Receivable, Fees Outstanding.
/// </summary>
public sealed record PositionType
{
    /// <summary>
    /// Unique code identifying this position type within the account type.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Human-readable name for the position type.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Accounting category for this position (Asset, Liability, etc.).
    /// </summary>
    public PositionCategory Category { get; }

    /// <summary>
    /// When true, this position is for tracking/memo purposes only and does not post to GL.
    /// Useful for tracking quantities, limits, or internal metrics.
    /// </summary>
    public bool IsMemo { get; }

    public PositionType(string code, string name, PositionCategory category, bool isMemo = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        Code = code;
        Name = name;
        Category = category;
        IsMemo = isMemo;
    }
}
