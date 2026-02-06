using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;

namespace AccountServicing.Domain.Tests.Helpers;

/// <summary>
/// Helper class to create savings account types matching the reference implementation.
/// Based on: https://github.com/igormusic/transaction-accounts/blob/main/tests/test_config.py
/// </summary>
public static class SavingsAccountHelper
{
    /// <summary>
    /// Creates a savings account type matching the reference implementation's create_savings_account.
    /// </summary>
    public static AccountType CreateSavingsAccountType()
    {
        var acc = new AccountType("savingsAccount", "Savings Account");

        var current = acc.AddPositionType("current", "current balance");
        var interestAccrued = acc.AddPositionType("accrued", "interest accrued");
        var withholding = acc.AddPositionType("withholding", "withholding tax");

        acc.AddPropertyType("monthlyFee", "Monthly Fee", DataType.Number, required: true, valueDated: true);
        acc.AddPropertyType("withholdingTax", "Withholding Tax Rate", DataType.Number, required: true, valueDated: true);

        acc.AddTransactionType("deposit", "Deposit")
            .AddPositionRule(TransactionOperation.Credit, current);

        var feeTransaction = acc.AddTransactionType("fee", "Fee")
            .AddPositionRule(TransactionOperation.Debit, current);

        var interestAccruedTransaction = acc.AddTransactionType("interestAccrued", "Interest Accrued", maximumPrecision: true)
            .AddPositionRule(TransactionOperation.Credit, interestAccrued);

        var capitalizedTransaction = acc.AddTransactionType("capitalized", "Interest Capitalized")
            .AddPositionRule(TransactionOperation.Credit, current)
            .AddPositionRule(TransactionOperation.Debit, interestAccrued);

        var withholdingTransaction = acc.AddTransactionType("withholdingTax", "Withholding Tax")
            .AddPositionRule(TransactionOperation.Credit, withholding);

        // Accrual schedule: daily from start date
        // Python: start_date_expression="account.start_date"
        var accrualSchedule = new ScheduleType(
            "accrual",
            "Accrual Schedule",
            ScheduleFrequency.Daily,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NoAdjustment,
            "1",
            "startDate");
        acc.AddScheduleType(accrualSchedule);

        // Compounding schedule: monthly from end of first month
        // Python: start_date_expression="account.start_date + relativedelta(month=+1) + relativedelta(days=-1)"
        // C# equivalent: startDate.AddMonths(1).AddDays(-1)
        // For Jan 1, 2019: Jan 1 + 1 month = Feb 1, then -1 day = Jan 31
        var compoundingSchedule = new ScheduleType(
            "compounding",
            "Compounding Schedule",
            ScheduleFrequency.Monthly,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NoAdjustment,
            "1",
            "startDate.AddMonths(1).AddDays(-1)");
        acc.AddScheduleType(compoundingSchedule);

        // Scheduled transactions
        // Python: account.monthlyFee[value_date]
        acc.AddScheduledTransaction(compoundingSchedule, ScheduledTransactionTiming.EndOfDay,
            feeTransaction, "monthlyFee.GetValue(valueDate)");

        // Python: account.current * accountType.interest.get_rate(value_date, account.current) / Decimal(365)
        acc.AddScheduledTransaction(accrualSchedule, ScheduledTransactionTiming.EndOfDay,
            interestAccruedTransaction, "current * interest.GetRate(valueDate, current) / 365");

        // Python: account.accrued
        acc.AddScheduledTransaction(compoundingSchedule, ScheduledTransactionTiming.EndOfDay,
            capitalizedTransaction, "accrued");

        // Rate table - matches Python exactly
        // Python: interest_rate.add_tier(date(2019, 1, 1), Decimal(10000), Decimal(0.03))
        //         interest_rate.add_tier(date(2019, 1, 1), Decimal(100000), Decimal(0.035))
        //         interest_rate.add_tier(date(2019, 1, 1), Decimal(50000), Decimal(0.04))
        var interestRate = acc.AddRateType("interest", "Interest Rate");
        interestRate.AddTier(new DateOnly(2019, 1, 1), 10000m, 0.03m);
        interestRate.AddTier(new DateOnly(2019, 1, 1), 100000m, 0.035m);
        interestRate.AddTier(new DateOnly(2019, 1, 1), 50000m, 0.04m);

        // Triggered transaction: withholding tax on capitalized interest
        // Python: transaction.amount * account.withholdingTax[value_date]
        acc.AddTriggerTransaction(capitalizedTransaction, withholdingTransaction,
            "transactionAmount * withholdingTax.GetValue(valueDate)");

        return acc;
    }

    /// <summary>
    /// Evaluates a savings account for one year from Jan 1, 2019 to Jan 1, 2020.
    /// Matches reference implementation's evaluate_account function.
    /// </summary>
    public static Account EvaluateAccount(
        AccountType accountType,
        decimal monthlyFee,
        decimal deposit,
        decimal withholdingTax)
    {
        var startDate = new DateOnly(2019, 1, 1);

        // Create properties matching Python pattern
        var monthlyFeeProperty = new PropertyValue();
        monthlyFeeProperty[startDate] = monthlyFee;

        var withholdingTaxProperty = new PropertyValue();
        withholdingTaxProperty[startDate] = withholdingTax;

        var valueDatedProperties = new Dictionary<string, PropertyValue>
        {
            ["monthlyFee"] = monthlyFeeProperty,
            ["withholdingTax"] = withholdingTaxProperty
        };

        // Create account with properties - constructor initializes schedules using expressions
        var account = new Account(startDate, accountType, valueDatedProperties);

        var valuation = new AccountValuation(account, accountType, new DateOnly(2020, 1, 1));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("deposit", deposit, startDate)
        });

        valuation.Forecast(new DateOnly(2020, 1, 1), externalTransactions);

        return account;
    }

    /// <summary>
    /// Evaluates account with withholding tax change mid-year.
    /// Matches reference implementation's evaluate_account_with_withholding_tax_change.
    /// </summary>
    public static Account EvaluateAccountWithWithholdingTaxChange(
        AccountType accountType,
        decimal monthlyFee,
        decimal deposit,
        decimal withholdingTax1,
        decimal withholdingTax2,
        DateOnly taxChangeDate)
    {
        var startDate = new DateOnly(2019, 1, 1);

        // Create properties with tax change
        var monthlyFeeProperty = new PropertyValue();
        monthlyFeeProperty[startDate] = monthlyFee;

        var withholdingTaxProperty = new PropertyValue();
        withholdingTaxProperty[startDate] = withholdingTax1;
        withholdingTaxProperty[taxChangeDate] = withholdingTax2;

        var valueDatedProperties = new Dictionary<string, PropertyValue>
        {
            ["monthlyFee"] = monthlyFeeProperty,
            ["withholdingTax"] = withholdingTaxProperty
        };

        // Create account with properties - constructor initializes schedules using expressions
        var account = new Account(startDate, accountType, valueDatedProperties);

        var valuation = new AccountValuation(account, accountType, new DateOnly(2020, 1, 1));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("deposit", deposit, startDate)
        });

        valuation.Forecast(new DateOnly(2020, 1, 1), externalTransactions);

        return account;
    }

    /// <summary>
    /// Creates a Euro calendar with holidays matching the reference implementation.
    /// </summary>
    public static Calendar CreateEuroCalendar()
    {
        return new Calendar("Euro Calendar", isDefault: true)
            .Add("GOOD FRIDAY", new DateOnly(2019, 4, 19))
            .Add("EASTER MONDAY", new DateOnly(2019, 4, 22))
            .Add("LABOUR DAY (01 MAY)", new DateOnly(2019, 5, 1))
            .Add("CHRISTMAS DAY (25 DEC)", new DateOnly(2019, 12, 25))
            .Add("BOXING DAY (26 DEC)", new DateOnly(2019, 12, 26))
            .Add("NEW YEARS DAY (01JAN)", new DateOnly(2020, 1, 1))
            .Add("GOOD FRIDAY", new DateOnly(2020, 4, 10))
            .Add("EASTER MONDAY", new DateOnly(2020, 4, 13))
            .Add("LABOUR DAY (01 MAY)", new DateOnly(2020, 5, 1))
            .Add("CHRISTMAS DAY (25 DEC)", new DateOnly(2020, 12, 25));
    }
}
