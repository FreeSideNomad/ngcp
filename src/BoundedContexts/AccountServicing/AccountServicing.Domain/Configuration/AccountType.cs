namespace AccountServicing.Domain.Configuration;

/// <summary>
/// The main configuration aggregate that defines the behavior of an account product.
/// This is the knowledge-level model that captures the rules and structure for a type of account.
///
/// AccountType defines:
/// - What positions (balances) the account tracks
/// - What transactions can be performed
/// - What schedules automate activities
/// - What dates and properties the account maintains
///
/// Examples: SavingsAccount, TermLoan, CreditCard, FixedDeposit
/// </summary>
public sealed record AccountType
{
    /// <summary>
    /// Unique code identifying this account type.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Human-readable name for the account type.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Detailed description of the account type and its purpose.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Whether this account type is currently available for new accounts.
    /// </summary>
    public bool IsActive { get; }

    /// <summary>
    /// Position types that define what balances this account tracks.
    /// </summary>
    public IReadOnlyList<PositionType> PositionTypes { get; }

    /// <summary>
    /// Transaction types that define what operations can be performed.
    /// </summary>
    public IReadOnlyList<TransactionType> TransactionTypes { get; }

    /// <summary>
    /// Schedule types that define automated activities.
    /// </summary>
    public IReadOnlyList<ScheduleType> ScheduleTypes { get; }

    /// <summary>
    /// Date types that define named dates on the account.
    /// </summary>
    public IReadOnlyList<DateType> DateTypes { get; }

    /// <summary>
    /// Property types that define custom properties on the account.
    /// </summary>
    public IReadOnlyList<PropertyType> PropertyTypes { get; }

    /// <summary>
    /// Calendar code for business day calculations.
    /// References an external calendar definition.
    /// </summary>
    public string? CalendarCode { get; }

    public AccountType(
        string code,
        string name,
        string description,
        bool isActive = true,
        IEnumerable<PositionType>? positionTypes = null,
        IEnumerable<TransactionType>? transactionTypes = null,
        IEnumerable<ScheduleType>? scheduleTypes = null,
        IEnumerable<DateType>? dateTypes = null,
        IEnumerable<PropertyType>? propertyTypes = null,
        string? calendarCode = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        ArgumentNullException.ThrowIfNull(description, nameof(description));

        Code = code;
        Name = name;
        Description = description;
        IsActive = isActive;
        PositionTypes = (positionTypes?.ToList() ?? []).AsReadOnly();
        TransactionTypes = (transactionTypes?.ToList() ?? []).AsReadOnly();
        ScheduleTypes = (scheduleTypes?.ToList() ?? []).AsReadOnly();
        DateTypes = (dateTypes?.ToList() ?? []).AsReadOnly();
        PropertyTypes = (propertyTypes?.ToList() ?? []).AsReadOnly();
        CalendarCode = calendarCode;

        ValidateReferences();
    }

    /// <summary>
    /// Validates that all internal references are consistent.
    /// </summary>
    private void ValidateReferences()
    {
        var positionCodes = PositionTypes.Select(p => p.Code).ToHashSet();

        // Validate transaction rules reference valid position types
        foreach (var transactionType in TransactionTypes)
        {
            foreach (var rule in transactionType.Rules)
            {
                if (!positionCodes.Contains(rule.PositionTypeCode))
                {
                    throw new ArgumentException(
                        $"Transaction type '{transactionType.Code}' references unknown position type '{rule.PositionTypeCode}'.");
                }
            }
        }

        var transactionCodes = TransactionTypes.Select(t => t.Code).ToHashSet();

        // Validate scheduled transactions reference valid transaction types
        foreach (var scheduleType in ScheduleTypes)
        {
            foreach (var scheduledTx in scheduleType.ScheduledTransactions)
            {
                if (!transactionCodes.Contains(scheduledTx.TransactionTypeCode))
                {
                    throw new ArgumentException(
                        $"Schedule type '{scheduleType.Code}' references unknown transaction type '{scheduledTx.TransactionTypeCode}'.");
                }
            }
        }
    }

    /// <summary>
    /// Gets a position type by its code, or null if not found.
    /// </summary>
    public PositionType? GetPositionType(string code) =>
        PositionTypes.FirstOrDefault(p => p.Code == code);

    /// <summary>
    /// Gets a transaction type by its code, or null if not found.
    /// </summary>
    public TransactionType? GetTransactionType(string code) =>
        TransactionTypes.FirstOrDefault(t => t.Code == code);

    /// <summary>
    /// Gets a schedule type by its code, or null if not found.
    /// </summary>
    public ScheduleType? GetScheduleType(string code) =>
        ScheduleTypes.FirstOrDefault(s => s.Code == code);

    /// <summary>
    /// Gets a date type by its code, or null if not found.
    /// </summary>
    public DateType? GetDateType(string code) =>
        DateTypes.FirstOrDefault(d => d.Code == code);

    /// <summary>
    /// Gets a property type by its code, or null if not found.
    /// </summary>
    public PropertyType? GetPropertyType(string code) =>
        PropertyTypes.FirstOrDefault(p => p.Code == code);
}
