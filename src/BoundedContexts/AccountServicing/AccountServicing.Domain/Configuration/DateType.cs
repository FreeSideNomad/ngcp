namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a named date that can be stored on an account.
/// Named dates are used for tracking important milestones and scheduling.
/// Examples: ValueDate, MaturityDate, NextInterestDate, LastStatementDate
/// </summary>
public sealed record DateType
{
    /// <summary>
    /// Unique code identifying this date type within the account type.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Human-readable name for the date type.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Whether this date must be set when creating an account.
    /// </summary>
    public bool IsRequired { get; }

    /// <summary>
    /// Optional expression to calculate the default value for this date.
    /// Evaluated at account creation if no value is provided.
    /// Examples: "Today", "ValueDate.AddMonths(12)", "EndOfMonth(Today)"
    /// </summary>
    public string? DefaultExpression { get; }

    public DateType(string code, string name, bool isRequired = false, string? defaultExpression = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        Code = code;
        Name = name;
        IsRequired = isRequired;
        DefaultExpression = defaultExpression;
    }
}
