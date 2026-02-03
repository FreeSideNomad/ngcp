namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Data types supported for custom account properties.
/// </summary>
public enum PropertyDataType
{
    /// <summary>
    /// Text values.
    /// </summary>
    Text,

    /// <summary>
    /// Whole number values.
    /// </summary>
    WholeNumber,

    /// <summary>
    /// Decimal number values (for rates, percentages, etc.).
    /// </summary>
    Number,

    /// <summary>
    /// Date values (without time component).
    /// </summary>
    Date,

    /// <summary>
    /// True/false values.
    /// </summary>
    Flag
}
