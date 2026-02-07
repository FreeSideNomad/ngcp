using System.Globalization;
using AccountServicing.Domain.Configuration;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// An account instance.
/// </summary>
public sealed class Account
{
    public DateOnly StartDate { get; }
    public string AccountTypeName { get; }
    public Dictionary<string, Position> Positions { get; } = new();
    public Dictionary<string, PropertyValue> ValueDatedProperties { get; } = new();
    public Dictionary<string, object?> Properties { get; } = new();
    public Dictionary<string, DateOnly> Dates { get; } = new();
    public Dictionary<string, Schedule> Schedules { get; } = new();
    public List<AccountScheduledTransaction> ScheduledTransactions { get; } = [];
    public List<Transaction> Transactions { get; set; } = [];
    public Dictionary<string, Instalment> Instalments { get; } = new();

    public Account(DateOnly startDate, string accountTypeName)
    {
        StartDate = startDate;
        AccountTypeName = accountTypeName;
    }

    public Account(DateOnly startDate, AccountType accountType) : this(startDate, accountType.Name)
    {
        ValidateProperties(accountType);
        InitializePositions(accountType);
        InitializeSchedules(accountType);
        InitializeScheduledTransactions(accountType);
        InitializeInstalment(accountType);
    }

    /// <summary>
    /// Creates an account with value-dated properties, matching Python's pattern where
    /// properties are passed to the constructor so they're available during initialization.
    /// </summary>
    public Account(
        DateOnly startDate,
        AccountType accountType,
        Dictionary<string, PropertyValue> valueDatedProperties) : this(startDate, accountType.Name)
    {
        // Copy properties first so they're available during validation and initialization
        foreach (var kvp in valueDatedProperties)
        {
            ValueDatedProperties[kvp.Key] = kvp.Value;
        }

        ValidateProperties(accountType);
        InitializePositions(accountType);
        InitializeSchedules(accountType);
        InitializeScheduledTransactions(accountType);
        InitializeInstalment(accountType);
    }

    private void ValidateProperties(AccountType accountType)
    {
        foreach (var propertyType in accountType.PropertyTypes)
        {
            if (propertyType.ValueDated)
            {
                if (!ValueDatedProperties.ContainsKey(propertyType.Name))
                {
                    throw new InvalidOperationException(
                        $"Value dated property {propertyType.Name} is required for account type {accountType.Name}");
                }
            }
            else
            {
                if (!Properties.ContainsKey(propertyType.Name))
                {
                    throw new InvalidOperationException(
                        $"Property {propertyType.Name} is required for account type {accountType.Name}");
                }
            }
        }
    }

    private void InitializeSchedules(AccountType accountType)
    {
        foreach (var scheduleType in accountType.ScheduleTypes)
        {
            if (Schedules.ContainsKey(scheduleType.Name))
            {
                continue;
            }

            var locals = new Dictionary<string, object?>
            {
                ["accountType"] = accountType,
                ["account"] = this,
                ["value_date"] = StartDate
            };

            var startDateResult = Evaluate(scheduleType.StartDateExpression, locals);
            var intervalResult = Evaluate(scheduleType.IntervalExpression, locals);

            var schedule = new Schedule(
                startDate: ToDateOnly(startDateResult),
                endType: scheduleType.EndType,
                frequency: scheduleType.Frequency,
                interval: Convert.ToInt32(intervalResult, CultureInfo.InvariantCulture),
                adjustment: scheduleType.BusinessDayAdjustment);

            if (scheduleType.EndDateExpression != null)
            {
                schedule.EndDate = ToDateOnly(Evaluate(scheduleType.EndDateExpression, locals));
            }

            if (scheduleType.NumberOfRepeatsExpression != null)
            {
                schedule.NumberOfRepeats = Convert.ToInt32(Evaluate(scheduleType.NumberOfRepeatsExpression, locals), CultureInfo.InvariantCulture);
            }

            Schedules[scheduleType.Name] = schedule;
        }
    }

    /// <summary>
    /// Initializes scheduled transactions from an account type configuration.
    /// Can be called after construction when using the simple constructor.
    /// </summary>
    public void InitializeScheduledTransactions(AccountType accountType)
    {
        foreach (var st in accountType.ScheduledTransactions)
        {
            // For template-based transactions without date limits, skip if already exists
            if (ScheduledTransactions.Any(x => x.Name == st.Name))
            {
                continue;
            }

            var accountSt = new AccountScheduledTransaction
            {
                Name = st.Name,
                ScheduleName = st.ScheduleName,
                Timing = st.Timing,
                GeneratedTransactionType = st.GeneratedTransactionType,
                AmountExpression = st.AmountExpression,
                Enabled = true
            };

            ScheduledTransactions.Add(accountSt);
        }
    }

    private void InitializePositions(AccountType accountType)
    {
        foreach (var transactionType in accountType.TransactionTypes)
        {
            foreach (var rule in transactionType.PositionRules)
            {
                if (!Positions.ContainsKey(rule.PositionTypeName))
                {
                    Positions[rule.PositionTypeName] = new Position();
                }
            }
        }
    }

    private void InitializeInstalment(AccountType accountType)
    {
        var instalmentType = accountType.InstalmentType;

        if (instalmentType != null && Instalments.Count == 0)
        {
            var schedule = Schedules[instalmentType.ScheduleName];
            var allDates = schedule.GetAllDates(StartDate.AddYears(50));

            foreach (var dateValue in allDates)
            {
                var key = dateValue.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                Instalments[key] = new Instalment(0m, false);
            }
        }
    }

    public void ApplyCalculatedInstalment(decimal amount)
    {
        foreach (var instalment in Instalments.Values)
        {
            if (!instalment.IsFixed)
            {
                instalment.Amount = amount;
            }
        }
    }

    public Dictionary<string, decimal> AddTransaction(Transaction transaction, TransactionType transactionType)
    {
        var updatedPositions = new Dictionary<string, decimal>();

        foreach (var rule in transactionType.PositionRules)
        {
            var position = Positions[rule.PositionTypeName];
            position.ApplyOperation(rule.Operation, transaction.Amount);
            updatedPositions[rule.PositionTypeName] = position.Amount;
        }

        Transactions.Add(transaction);

        return updatedPositions;
    }

    /// <summary>
    /// Evaluates an expression with the given locals/context.
    /// </summary>
    public static object? Evaluate(string expression, Dictionary<string, object?>? locals)
    {
        var context = new EvaluationContext
        {
            Variables = locals ?? new Dictionary<string, object?>()
        };

        // Extract typed context from locals
        if (locals != null)
        {
            if (locals.TryGetValue("account", out var accountObj) && accountObj is Account account)
            {
                context = context with { Account = account };
            }

            if (locals.TryGetValue("accountType", out var accountTypeObj) && accountTypeObj is AccountType accountType)
            {
                context = context with { AccountType = accountType };
            }

            if (locals.TryGetValue("valueDate", out var valueDateObj))
            {
                var valueDate = valueDateObj switch
                {
                    DateOnly d => d,
                    DateTime dt => DateOnly.FromDateTime(dt),
                    _ => DateOnly.MinValue
                };
                context = context with { ValueDate = valueDate };
            }

            if (locals.TryGetValue("transaction", out var transactionObj) && transactionObj is Transaction transaction)
            {
                context = context with { Transaction = transaction };
            }
        }

        return ExpressionEvaluator.Evaluate(expression, context);
    }

    /// <summary>
    /// Gets a position amount by name.
    /// </summary>
    public decimal GetPositionAmount(string name)
    {
        return Positions.TryGetValue(name, out var position) ? position.Amount : 0m;
    }

    /// <summary>
    /// Gets a property value by name.
    /// </summary>
    public object? GetProperty(string name)
    {
        return Properties.TryGetValue(name, out var value) ? value : null;
    }

    /// <summary>
    /// Gets a date value by name.
    /// </summary>
    public DateOnly? GetDate(string name)
    {
        return Dates.TryGetValue(name, out var value) ? value : null;
    }

    /// <summary>
    /// Converts an expression result to DateOnly, handling both DateOnly and DateTime.
    /// </summary>
    private static DateOnly ToDateOnly(object? result)
    {
        return result switch
        {
            DateOnly d => d,
            DateTime dt => DateOnly.FromDateTime(dt),
            _ => throw new InvalidOperationException($"Expected date result, got {result?.GetType().Name}")
        };
    }
}
