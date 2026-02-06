namespace AccountServicing.Domain.Configuration;

/// <summary>
/// The main configuration that defines an account product.
/// </summary>
public sealed class AccountType
{
    public string Name { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public List<TransactionType> TransactionTypes { get; init; } = [];
    public List<PositionType> PositionTypes { get; init; } = [];
    public List<DateType> DateTypes { get; init; } = [];
    public Dictionary<string, RateType> RateTypes { get; init; } = new();
    public List<TriggeredTransaction> TriggeredTransactions { get; init; } = [];
    public List<ScheduleType> ScheduleTypes { get; init; } = [];
    public List<PropertyType> PropertyTypes { get; init; } = [];
    public List<ScheduledTransaction> ScheduledTransactions { get; init; } = [];
    public InstalmentType? InstalmentType { get; set; }

    public AccountType() { }

    public AccountType(string name, string label)
    {
        Name = name;
        Label = label;
    }

    public PropertyType AddPropertyType(string name, string label, DataType dataType, bool required = true, bool valueDated = false)
    {
        var propertyType = new PropertyType(name, label, dataType, required, valueDated);
        PropertyTypes.Add(propertyType);
        return propertyType;
    }

    public DateType AddDateType(string name, string label)
    {
        var dateType = new DateType(name, label);
        DateTypes.Add(dateType);
        return dateType;
    }

    public TransactionType AddTransactionType(string name, string label, bool maximumPrecision = false)
    {
        var transactionType = new TransactionType(name, label, maximumPrecision);
        TransactionTypes.Add(transactionType);
        return transactionType;
    }

    public PositionType AddPositionType(string name, string label)
    {
        var positionType = new PositionType(name, label);
        PositionTypes.Add(positionType);
        return positionType;
    }

    public RateType AddRateType(string name, string label)
    {
        var rateType = new RateType(name, label);
        RateTypes[name] = rateType;
        return rateType;
    }

    public void AddTriggerTransaction(
        TransactionType triggerTransactionType,
        TransactionType generatedTransactionType,
        string amountExpression)
    {
        var triggeredTransaction = new TriggeredTransaction(
            triggerTransactionType.Name,
            generatedTransactionType.Name,
            amountExpression);
        TriggeredTransactions.Add(triggeredTransaction);
    }

    public void AddScheduleType(ScheduleType scheduleType)
    {
        ScheduleTypes.Add(scheduleType);
    }

    public void AddScheduledTransaction(
        ScheduleType scheduleType,
        ScheduledTransactionTiming timing,
        TransactionType generatedTransactionType,
        string amountExpression)
    {
        var scheduledTransaction = new ScheduledTransaction(
            generatedTransactionType.Name,
            scheduleType.Name,
            timing,
            generatedTransactionType.Name,
            amountExpression);
        ScheduledTransactions.Add(scheduledTransaction);
    }

    public TransactionType GetTransactionType(string transactionTypeName)
    {
        return TransactionTypes.First(tt => tt.Name == transactionTypeName);
    }

    public RateType GetRateType(string rateTypeName)
    {
        return RateTypes[rateTypeName];
    }

    public TriggeredTransaction? GetTriggerTransaction(string triggerTransactionTypeName)
    {
        return TriggeredTransactions.FirstOrDefault(
            tt => tt.TriggerTransactionTypeName == triggerTransactionTypeName);
    }

    public void AddInstalmentType(
        string name,
        string label,
        ScheduledTransactionTiming timing,
        string transactionType,
        string propertyName,
        string solveForZeroPosition,
        string solveForDate,
        string scheduleName)
    {
        InstalmentType = new InstalmentType(
            name,
            label,
            timing,
            scheduleName,
            transactionType,
            propertyName,
            solveForZeroPosition,
            solveForDate);
    }
}
