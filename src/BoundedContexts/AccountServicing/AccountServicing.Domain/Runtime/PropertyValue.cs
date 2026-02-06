namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A value-dated property value on an account.
/// </summary>
public sealed class PropertyValue
{
    public Dictionary<DateOnly, object?> Value { get; } = new();

    public object? this[DateOnly valueDate]
    {
        get
        {
            var dates = Value.Keys.Where(d => d <= valueDate).ToList();
            if (dates.Count == 0)
            {
                throw new InvalidOperationException($"No value found for date {valueDate}");
            }

            var indexDate = dates.Max();
            return Value[indexDate];
        }
        set => Value[valueDate] = value;
    }
}
