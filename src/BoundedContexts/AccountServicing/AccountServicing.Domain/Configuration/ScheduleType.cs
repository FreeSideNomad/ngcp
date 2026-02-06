namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a schedule for recurring events on an account.
/// </summary>
public sealed record ScheduleType
{
    public string Name { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public ScheduleFrequency Frequency { get; init; }
    public ScheduleEndType EndType { get; init; }
    public BusinessDayAdjustment BusinessDayAdjustment { get; init; }
    public string IntervalExpression { get; init; } = "1";
    public string StartDateExpression { get; init; } = string.Empty;
    public string? EndDateExpression { get; init; }
    public string? NumberOfRepeatsExpression { get; init; }
    public string? IncludeDatesExpression { get; init; }
    public string? ExcludeDatesExpression { get; init; }
    public bool Editable { get; init; }

    public ScheduleType() { }

    public ScheduleType(
        string name,
        string label,
        ScheduleFrequency frequency,
        ScheduleEndType endType,
        BusinessDayAdjustment businessDayAdjustment,
        string intervalExpression,
        string startDateExpression,
        string? endDateExpression = null,
        string? numberOfRepeatsExpression = null,
        string? includeDatesExpression = null,
        string? excludeDatesExpression = null,
        bool editable = true)
    {
        Name = name;
        Label = label;
        Frequency = frequency;
        EndType = endType;
        BusinessDayAdjustment = businessDayAdjustment;
        IntervalExpression = intervalExpression;
        StartDateExpression = startDateExpression;
        EndDateExpression = endDateExpression;
        NumberOfRepeatsExpression = numberOfRepeatsExpression;
        IncludeDatesExpression = includeDatesExpression;
        ExcludeDatesExpression = excludeDatesExpression;
        Editable = editable;
    }
}
