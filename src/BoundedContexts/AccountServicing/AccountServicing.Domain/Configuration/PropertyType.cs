namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a custom property that can be stored on an account.
/// Properties allow product-specific data to be captured without schema changes.
/// Examples: InterestRate, CreditLimit, OverdraftLimit, TierLevel
/// </summary>
public sealed record PropertyType
{
    /// <summary>
    /// Unique code identifying this property type within the account type.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Human-readable name for the property type.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The data type for values of this property.
    /// </summary>
    public PropertyDataType DataType { get; }

    /// <summary>
    /// Whether this property must be set when creating an account.
    /// </summary>
    public bool IsRequired { get; }

    /// <summary>
    /// Optional expression to calculate the default value for this property.
    /// Evaluated at account creation if no value is provided.
    /// Examples: "0.05", "Today.AddYears(1)", "true"
    /// </summary>
    public string? DefaultExpression { get; }

    /// <summary>
    /// Optional expression to validate property values.
    /// Should evaluate to a boolean. True means valid.
    /// Examples: "Value >= 0", "Value >= 0 and Value &lt;= 1", "Value.Length &lt;= 100"
    /// </summary>
    public string? ValidationExpression { get; }

    public PropertyType(
        string code,
        string name,
        PropertyDataType dataType,
        bool isRequired = false,
        string? defaultExpression = null,
        string? validationExpression = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        Code = code;
        Name = name;
        DataType = dataType;
        IsRequired = isRequired;
        DefaultExpression = defaultExpression;
        ValidationExpression = validationExpression;
    }
}
