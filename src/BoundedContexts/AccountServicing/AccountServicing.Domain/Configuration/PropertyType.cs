namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a custom property on an account.
/// </summary>
public sealed record PropertyType
{
    public string Name { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public DataType DataType { get; init; }
    public bool Required { get; init; } = true;
    public bool ValueDated { get; init; }

    public PropertyType() { }

    public PropertyType(
        string name,
        string label,
        DataType dataType,
        bool required = true,
        bool valueDated = false)
    {
        Name = name;
        Label = label;
        DataType = dataType;
        Required = required;
        ValueDated = valueDated;
    }
}
