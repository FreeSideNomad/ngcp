namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a named date on an account.
/// </summary>
public sealed record DateType
{
    public string Name { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public bool Required { get; init; } = true;

    /// <summary>
    /// Expression for fully calculated dates (no user input).
    /// Example: "StartDate.AddYears(25)"
    /// </summary>
    public string? ValueExpression { get; init; }

    /// <summary>
    /// Expression for default value (user can override).
    /// Example: "StartDate.AddMonths(1)"
    /// </summary>
    public string? DefaultExpression { get; init; }

    public DateType() { }

    public DateType(string name, string label, bool required = true)
    {
        Name = name;
        Label = label;
        Required = required;
    }
}
