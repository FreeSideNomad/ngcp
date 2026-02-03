using AccountServicing.Domain.Primitives;
using NGCP.SharedKernel.Abstractions;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Represents a single debit or credit entry within a transaction.
/// Each entry affects exactly one position.
/// </summary>
public sealed class TransactionEntry : IEntity
{
    /// <summary>
    /// Unique identifier for this entry.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// The transaction this entry belongs to.
    /// </summary>
    public Guid TransactionId { get; private set; }

    /// <summary>
    /// The position this entry affects.
    /// </summary>
    public Guid PositionId { get; private set; }

    /// <summary>
    /// Code of the position type (denormalized for querying).
    /// </summary>
    public string PositionTypeCode { get; private set; }

    /// <summary>
    /// The monetary amount of this entry.
    /// </summary>
    public Money Amount { get; private set; }

    /// <summary>
    /// Whether this is a debit or credit entry.
    /// </summary>
    public EntryType EntryType { get; private set; }

    /// <summary>
    /// The value date when this entry takes effect.
    /// </summary>
    public DateOnly ValueDate { get; private set; }

    /// <summary>
    /// Timestamp when this entry was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private TransactionEntry()
    {
        // For ORM/serialization
        PositionTypeCode = string.Empty;
    }

    internal TransactionEntry(
        Guid transactionId,
        Guid positionId,
        string positionTypeCode,
        Money amount,
        EntryType entryType,
        DateOnly valueDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(positionTypeCode, nameof(positionTypeCode));

        Id = Guid.NewGuid();
        TransactionId = transactionId;
        PositionId = positionId;
        PositionTypeCode = positionTypeCode;
        Amount = amount;
        EntryType = entryType;
        ValueDate = valueDate;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
