namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Status of a transaction in its lifecycle.
/// </summary>
public enum TransactionStatus
{
    /// <summary>
    /// Transaction is pending execution.
    /// </summary>
    Pending,

    /// <summary>
    /// Transaction has been posted and affected positions.
    /// </summary>
    Posted,

    /// <summary>
    /// Transaction has been reversed.
    /// </summary>
    Reversed,

    /// <summary>
    /// Transaction was rejected due to validation failure.
    /// </summary>
    Rejected
}
