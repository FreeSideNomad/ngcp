namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Status of an account in its lifecycle.
/// </summary>
public enum AccountStatus
{
    /// <summary>
    /// Account is in setup, not yet active.
    /// </summary>
    Pending,

    /// <summary>
    /// Account is active and operational.
    /// </summary>
    Active,

    /// <summary>
    /// Account is suspended (temporary hold).
    /// </summary>
    Suspended,

    /// <summary>
    /// Account is closed and no longer operational.
    /// </summary>
    Closed,

    /// <summary>
    /// Account is dormant (inactive for extended period).
    /// </summary>
    Dormant
}
