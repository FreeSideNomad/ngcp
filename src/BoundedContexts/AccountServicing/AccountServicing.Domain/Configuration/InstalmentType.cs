namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines an instalment payment configuration.
/// </summary>
public sealed record InstalmentType
{
    public string Name { get; init; } = "";
    public string Label { get; init; } = "";
    public ScheduledTransactionTiming Timing { get; init; }
    public string ScheduleName { get; init; } = "";
    public string TransactionType { get; init; } = "";
    public string PropertyName { get; init; } = "";
    public string SolveForZeroPosition { get; init; } = "";
    public string SolveForDate { get; init; } = "";

    public InstalmentType() { }

    public InstalmentType(
        string name,
        string label,
        ScheduledTransactionTiming timing,
        string scheduleName,
        string transactionType,
        string propertyName,
        string solveForZeroPosition,
        string solveForDate)
    {
        Name = name;
        Label = label;
        Timing = timing;
        ScheduleName = scheduleName;
        TransactionType = transactionType;
        PropertyName = propertyName;
        SolveForZeroPosition = solveForZeroPosition;
        SolveForDate = solveForDate;
    }
}
