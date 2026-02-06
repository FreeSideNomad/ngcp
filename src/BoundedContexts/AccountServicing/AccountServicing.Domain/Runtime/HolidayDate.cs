namespace AccountServicing.Domain.Runtime;

/// <summary>
/// A holiday date in a calendar.
/// </summary>
public sealed record HolidayDate
{
    public string Description { get; init; }
    public DateOnly Value { get; init; }

    public HolidayDate(string description, DateOnly value)
    {
        Description = description;
        Value = value;
    }
}
