namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a type of schedule for automated account activities.
/// Schedules generate dates based on frequency and business day conventions,
/// then execute associated transactions on those dates.
/// </summary>
public sealed record ScheduleType
{
    /// <summary>
    /// Unique code identifying this schedule type within the account type.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Human-readable name for the schedule type.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// How often scheduled events occur.
    /// </summary>
    public ScheduleFrequency Frequency { get; }

    /// <summary>
    /// Business day convention for adjusting dates that fall on non-business days.
    /// Examples: "Following", "ModifiedFollowing", "Preceding", "NoAdjustment"
    /// If null, dates are not adjusted for business days.
    /// </summary>
    public string? BusinessDayConvention { get; }

    /// <summary>
    /// Optional expression to calculate the end date for the schedule.
    /// If null, the schedule continues indefinitely or until account maturity.
    /// Examples: "MaturityDate", "StartDate.AddYears(5)"
    /// </summary>
    public string? EndDateExpression { get; }

    /// <summary>
    /// Transactions to execute on each scheduled date.
    /// </summary>
    public IReadOnlyList<ScheduledTransactionType> ScheduledTransactions { get; }

    public ScheduleType(
        string code,
        string name,
        ScheduleFrequency frequency,
        string? businessDayConvention = null,
        string? endDateExpression = null,
        IEnumerable<ScheduledTransactionType>? scheduledTransactions = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        Code = code;
        Name = name;
        Frequency = frequency;
        BusinessDayConvention = businessDayConvention;
        EndDateExpression = endDateExpression;
        ScheduledTransactions = (scheduledTransactions?.ToList() ?? []).AsReadOnly();
    }
}
