using NGCP.SharedKernel.Abstractions;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Represents a named date value on an account.
/// This is the operational-level instance of a DateType.
/// Examples: MaturityDate, NextPaymentDate, LastAccrualDate.
/// </summary>
public sealed class AccountDate : IEntity
{
    /// <summary>
    /// Unique identifier for this date record.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// The account this date belongs to.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <summary>
    /// Code of the date type from configuration.
    /// </summary>
    public string DateTypeCode { get; private set; }

    /// <summary>
    /// The date value.
    /// </summary>
    public DateOnly? Value { get; private set; }

    /// <summary>
    /// Timestamp when this date was last modified.
    /// </summary>
    public DateTimeOffset LastModifiedAt { get; private set; }

    private AccountDate()
    {
        // For ORM/serialization
        DateTypeCode = string.Empty;
    }

    internal AccountDate(Guid accountId, string dateTypeCode, DateOnly? initialValue = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dateTypeCode, nameof(dateTypeCode));

        Id = Guid.NewGuid();
        AccountId = accountId;
        DateTypeCode = dateTypeCode;
        Value = initialValue;
        LastModifiedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Sets the date value.
    /// </summary>
    internal void SetValue(DateOnly? value)
    {
        Value = value;
        LastModifiedAt = DateTimeOffset.UtcNow;
    }
}
