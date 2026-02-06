namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a type of position (balance container) on an account.
/// </summary>
public sealed record PositionType
{
    public string Name { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;

    public PositionType() { }

    public PositionType(string name, string label)
    {
        Name = name;
        Label = label;
    }
}
