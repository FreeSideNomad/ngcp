using AccountServicing.Domain.Configuration;
using NGCP.SharedKernel.Abstractions;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Represents a custom property value on an account.
/// This is the operational-level instance of a PropertyType.
/// Examples: InterestRate, OverdraftLimit, CustomerSegment.
/// </summary>
public sealed class AccountProperty : IEntity
{
    /// <summary>
    /// Unique identifier for this property record.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// The account this property belongs to.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <summary>
    /// Code of the property type from configuration.
    /// </summary>
    public string PropertyTypeCode { get; private set; }

    /// <summary>
    /// The property value stored as a string.
    /// Use the typed accessor methods for proper conversion.
    /// </summary>
    public string? Value { get; private set; }

    /// <summary>
    /// The data type of this property (denormalized for querying).
    /// </summary>
    public PropertyDataType DataType { get; private set; }

    /// <summary>
    /// Timestamp when this property was last modified.
    /// </summary>
    public DateTimeOffset LastModifiedAt { get; private set; }

    private AccountProperty()
    {
        // For ORM/serialization
        PropertyTypeCode = string.Empty;
    }

    internal AccountProperty(Guid accountId, string propertyTypeCode, PropertyDataType dataType, string? initialValue = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyTypeCode, nameof(propertyTypeCode));

        Id = Guid.NewGuid();
        AccountId = accountId;
        PropertyTypeCode = propertyTypeCode;
        DataType = dataType;
        Value = initialValue;
        LastModifiedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Sets the property value.
    /// </summary>
    internal void SetValue(string? value)
    {
        Value = value;
        LastModifiedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Gets the value as a string. Returns null if not set.
    /// </summary>
    public string? GetTextValue() => Value;

    /// <summary>
    /// Gets the value as a whole number. Returns null if not set or invalid.
    /// </summary>
    public int? GetWholeNumberValue()
    {
        if (string.IsNullOrEmpty(Value)) return null;
        return int.TryParse(Value, out var result) ? result : null;
    }

    /// <summary>
    /// Gets the value as a decimal number. Returns null if not set or invalid.
    /// </summary>
    public decimal? GetNumberValue()
    {
        if (string.IsNullOrEmpty(Value)) return null;
        return decimal.TryParse(Value, out var result) ? result : null;
    }

    /// <summary>
    /// Gets the value as a date. Returns null if not set or invalid.
    /// </summary>
    public DateOnly? GetDateValue()
    {
        if (string.IsNullOrEmpty(Value)) return null;
        return DateOnly.TryParse(Value, out var result) ? result : null;
    }

    /// <summary>
    /// Gets the value as a boolean. Returns null if not set.
    /// </summary>
    public bool? GetFlagValue()
    {
        if (string.IsNullOrEmpty(Value)) return null;
        return bool.TryParse(Value, out var result) ? result : null;
    }
}
