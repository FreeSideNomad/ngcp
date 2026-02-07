using System.Globalization;
using AccountServicing.Domain.Configuration;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Performs account valuation and forecasting.
/// </summary>
public sealed class AccountValuation
{
    public Account Account { get; }
    public AccountType AccountType { get; }
    public DateOnly ActionDate { get; }
    public bool Trace { get; set; }
    public List<TransactionTrace> TraceList { get; private set; } = [];

    public AccountValuation(Account account, AccountType accountType, DateOnly actionDate, bool trace = false)
    {
        Account = account;
        AccountType = accountType;
        ActionDate = actionDate;
        Trace = trace;
    }

    public void InitAccount()
    {
        // Ensure all position types from the account type exist
        foreach (var positionType in AccountType.PositionTypes)
        {
            if (!Account.Positions.ContainsKey(positionType.Name))
            {
                Account.Positions[positionType.Name] = new Position { Amount = 0m };
            }
        }

        // Zero out all positions
        foreach (var position in Account.Positions.Values)
        {
            position.Amount = 0m;
        }

        Account.Transactions = [];
        TraceList = [];
    }

    public void Forecast(DateOnly toValueDate, Dictionary<DateOnly, List<ExternalTransaction>> externalTransactions)
    {
        var valueDate = Account.StartDate;

        StartOfDay(valueDate);
        ProcessExternalTransactions(valueDate, externalTransactions);

        while (valueDate < toValueDate)
        {
            EndOfDay(valueDate);
            valueDate = valueDate.AddDays(1);
            StartOfDay(valueDate);
            ProcessExternalTransactions(valueDate, externalTransactions);
        }
    }

    public void ProcessExternalTransactions(
        DateOnly valueDate,
        Dictionary<DateOnly, List<ExternalTransaction>> externalTransactions)
    {
        if (externalTransactions.TryGetValue(valueDate, out var transactions))
        {
            foreach (var externalTransaction in transactions)
            {
                var transactionType = AccountType.GetTransactionType(externalTransaction.TransactionTypeName);
                CreateTransaction(transactionType, valueDate, externalTransaction.Amount, systemGenerated: false);
            }
        }
    }

    public void StartOfDay(DateOnly valueDate)
    {
        // Sort scheduled transactions by their generated transaction type's sequence number
        var sortedTransactions = Account.ScheduledTransactions
            .Where(st => st.Timing == ScheduledTransactionTiming.StartOfDay)
            .OrderBy(st => AccountType.GetTransactionType(st.GeneratedTransactionType).SequenceNumber);

        foreach (var scheduledTransaction in sortedTransactions)
        {
            CreateTransactionIfDue(valueDate, scheduledTransaction);
        }

        var valueDateStr = valueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (AccountType.InstalmentType != null)
        {
            if (AccountType.InstalmentType.Timing == ScheduledTransactionTiming.StartOfDay
                && Account.Instalments.TryGetValue(valueDateStr, out var instalment))
            {
                var transactionType = AccountType.GetTransactionType(AccountType.InstalmentType.TransactionType);
                CreateTransaction(transactionType, valueDate, instalment.Amount, systemGenerated: true);
            }
        }
    }

    private void CreateTransactionIfDue(DateOnly valueDate, AccountScheduledTransaction scheduledTransaction)
    {
        if (!scheduledTransaction.Enabled)
        {
            return;
        }

        if (scheduledTransaction.StartDate.HasValue && valueDate < scheduledTransaction.StartDate.Value)
        {
            return;
        }

        if (scheduledTransaction.EndDate.HasValue && valueDate > scheduledTransaction.EndDate.Value)
        {
            return;
        }

        // Skip if schedule doesn't exist (may not have been extracted)
        if (!Account.Schedules.TryGetValue(scheduledTransaction.ScheduleName, out var schedule))
        {
            return;
        }

        if (schedule.IsDue(valueDate))
        {
            // Check condition expression if present
            if (!string.IsNullOrEmpty(scheduledTransaction.ConditionExpression))
            {
                if (!EvaluateCondition(valueDate, scheduledTransaction.ConditionExpression))
                {
                    return; // Condition not met, skip this transaction
                }
            }

            var transactionType = AccountType.GetTransactionType(scheduledTransaction.GeneratedTransactionType);
            CreateCalculatedTransaction(valueDate, transactionType, scheduledTransaction.AmountExpression);
        }
    }

    private bool EvaluateCondition(DateOnly valueDate, string conditionExpression)
    {
        try
        {
            var locals = new Dictionary<string, object?>
            {
                ["accountType"] = AccountType,
                ["account"] = Account,
                ["valueDate"] = valueDate.ToDateTime(TimeOnly.MinValue)
            };

            var result = Account.Evaluate(conditionExpression, locals);

            // Handle various truthy values
            return result switch
            {
                bool b => b,
                int i => i != 0,
                double d => d != 0,
                decimal dec => dec != 0,
                _ => Convert.ToBoolean(result, CultureInfo.InvariantCulture)
            };
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Error evaluating condition '{conditionExpression}' on {valueDate}",
                ex);
        }
    }

    private void CreateCalculatedTransaction(
        DateOnly valueDate,
        TransactionType transactionType,
        string amountExpression)
    {
        try
        {
            var locals = new Dictionary<string, object?>
            {
                ["accountType"] = AccountType,
                ["account"] = Account,
                ["valueDate"] = valueDate.ToDateTime(TimeOnly.MinValue)
            };

            var amountResult = Account.Evaluate(amountExpression, locals);
            var amount = Convert.ToDecimal(amountResult, CultureInfo.InvariantCulture);

            // CreditPlus stores transaction amounts as absolute values.
            // The position operation (Debit/Credit) determines the direction of effect.
            // For liabilities, positions are negative, so calculated amounts are negative,
            // but CreditPlus stores the absolute value.
            amount = Math.Abs(amount);

            if (transactionType.MaximumPrecision)
            {
                // VB6 CreditPlus stores "maximum precision" transactions at 4 decimal places in DB
                amount = Math.Round(amount, 4, MidpointRounding.AwayFromZero);
            }
            else
            {
                amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
            }

            if (amount != 0m)
            {
                CreateTransaction(transactionType, valueDate, amount, systemGenerated: true);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Error calculating {transactionType.Name} on {valueDate} expression: {amountExpression}",
                ex);
        }
    }

    private void CreateTransaction(
        TransactionType transactionType,
        DateOnly valueDate,
        decimal amount,
        bool systemGenerated)
    {
        var transaction = new Transaction(
            actionDate: ActionDate,
            valueDate: valueDate,
            transactionType: transactionType.Name,
            amount: amount,
            systemGenerated: systemGenerated);

        var positions = Account.AddTransaction(transaction, transactionType);

        if (Trace)
        {
            TraceList.Add(new TransactionTrace(transaction, positions));
        }

        var triggeredTransaction = AccountType.GetTriggerTransaction(transactionType.Name);

        if (triggeredTransaction != null)
        {
            var locals = new Dictionary<string, object?>
            {
                ["transaction"] = transaction,
                ["accountType"] = AccountType,
                ["account"] = Account,
                ["valueDate"] = valueDate.ToDateTime(TimeOnly.MinValue)
            };

            var triggerAmountResult = Account.Evaluate(triggeredTransaction.AmountExpression, locals);
            var triggerAmount = Convert.ToDecimal(triggerAmountResult, CultureInfo.InvariantCulture);

            var generatedTransactionType = AccountType.GetTransactionType(
                triggeredTransaction.GeneratedTransactionType);

            CreateTransaction(generatedTransactionType, valueDate, triggerAmount, systemGenerated: true);
        }
    }

    public void EndOfDay(DateOnly valueDate)
    {
        // Sort scheduled transactions by their generated transaction type's sequence number
        var sortedTransactions = Account.ScheduledTransactions
            .Where(st => st.Timing == ScheduledTransactionTiming.EndOfDay)
            .OrderBy(st => AccountType.GetTransactionType(st.GeneratedTransactionType).SequenceNumber);

        foreach (var scheduledTransaction in sortedTransactions)
        {
            CreateTransactionIfDue(valueDate, scheduledTransaction);
        }
    }

    private decimal CalculateForInstalment(decimal value)
    {
        InitAccount();
        Account.ApplyCalculatedInstalment(value);

        var solveForDate = Account.Dates[AccountType.InstalmentType!.SolveForDate];
        Forecast(solveForDate, new Dictionary<DateOnly, List<ExternalTransaction>>());

        var result = Account.Positions[AccountType.InstalmentType.SolveForZeroPosition].Amount;
        return result;
    }

    public decimal SolveInstalment()
    {
        // Simple bisection solver - in production, use a proper numerical library
        var low = -100_000_000m;
        var high = 100_000_000m;
        var tolerance = 0.01m;

        while (high - low > tolerance)
        {
            var mid = (low + high) / 2;
            var result = CalculateForInstalment(mid);

            if (Math.Abs(result) < tolerance)
            {
                break;
            }

            if (result > 0)
            {
                low = mid;
            }
            else
            {
                high = mid;
            }
        }

        var amount = Math.Round((low + high) / 2, 2, MidpointRounding.AwayFromZero);
        Account.ApplyCalculatedInstalment(amount);

        return amount;
    }

    /// <summary>
    /// Groups external transactions by date.
    /// </summary>
    public static Dictionary<DateOnly, List<ExternalTransaction>> GroupByDate(
        IEnumerable<ExternalTransaction> externalTransactions)
    {
        return externalTransactions
            .GroupBy(t => t.ValueDate)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    /// <summary>
    /// Calculates the difference between original and new transaction lists.
    /// </summary>
    public static Dictionary<DateOnly, List<TransactionDifference>> ValuationDifference(
        List<Transaction> original,
        List<Transaction> newTransactions)
    {
        var originalGrouped = original
            .GroupBy(t => (t.ValueDate, t.TransactionType))
            .ToDictionary(g => g.Key, g => g.ToList());

        var newGrouped = newTransactions
            .GroupBy(t => (t.ValueDate, t.TransactionType))
            .ToDictionary(g => g.Key, g => g.ToList());

        var differenceList = GetDifference(originalGrouped, newGrouped).ToList();

        return differenceList
            .GroupBy(d => d.ValueDate)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    private static IEnumerable<TransactionDifference> GetDifference(
        Dictionary<(DateOnly, string), List<Transaction>> originalGrouped,
        Dictionary<(DateOnly, string), List<Transaction>> newGrouped)
    {
        var allKeys = originalGrouped.Keys.Union(newGrouped.Keys);

        foreach (var (valueDate, transactionType) in allKeys)
        {
            originalGrouped.TryGetValue((valueDate, transactionType), out var originalTransactions);
            newGrouped.TryGetValue((valueDate, transactionType), out var newTransactionsList);

            originalTransactions ??= [];
            newTransactionsList ??= [];

            var originalAmount = originalTransactions.Sum(t => t.Amount);
            var newAmount = newTransactionsList.Sum(t => t.Amount);

            if (originalAmount != newAmount)
            {
                yield return new TransactionDifference(
                    valueDate,
                    transactionType,
                    newAmount - originalAmount,
                    originalTransactions,
                    newTransactionsList);
            }
        }
    }
}
