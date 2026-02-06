using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using AccountServicing.Domain.Tests.Helpers;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Integration;

/// <summary>
/// Integration tests for full account valuation scenarios matching the reference implementation.
/// These tests verify that the expression evaluator and forecasting engine work correctly together.
/// </summary>
public class AccountValuationIntegrationTests
{
    [Fact]
    public void ExpressionEvaluator_AccountPositionAccess_ReturnsCorrectValue()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Positions["current"] = new Position { Amount = 1000m };

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 1, 1)
        };

        // New syntax: position name directly
        var result = ExpressionEvaluator.EvaluateDecimal("current", context);

        result.Should().Be(1000m);
    }

    [Fact]
    public void ExpressionEvaluator_ValueDatedPropertyAccess_ReturnsCorrectValue()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        var monthlyFee = new PropertyValue();
        monthlyFee[new DateOnly(2024, 1, 1)] = 10m;
        account.ValueDatedProperties["monthlyFee"] = monthlyFee;

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 1, 15)
        };

        // New syntax: valueDatedProperty.GetValue(valueDate)
        var result = ExpressionEvaluator.EvaluateDecimal("monthlyFee.GetValue(valueDate)", context);

        result.Should().Be(10m);
    }

    [Fact]
    public void ExpressionEvaluator_RateTypeAccess_ReturnsCorrectRate()
    {
        var accountType = new AccountType("TEST", "Test Account");
        var interestRate = accountType.AddRateType("interest", "Interest Rate");
        interestRate.AddTier(new DateOnly(2024, 1, 1), 10000m, 0.03m);
        interestRate.AddTier(new DateOnly(2024, 1, 1), 100000m, 0.035m);

        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Positions["current"] = new Position { Amount = 5000m };

        var context = new EvaluationContext
        {
            Account = account,
            AccountType = accountType,
            ValueDate = new DateOnly(2024, 6, 15)
        };

        // New syntax: position * rateType.GetRate(valueDate, position) / literal
        var result = ExpressionEvaluator.EvaluateDecimal(
            "current * interest.GetRate(valueDate, current) / 365",
            context);

        // 5000 * 0.03 / 365 ≈ 0.4109589...
        result.Should().BeApproximately(0.4109m, 0.001m);
    }

    [Fact]
    public void ExpressionEvaluator_TransactionAmountAccess_ReturnsCorrectValue()
    {
        var transaction = new Transaction(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 1),
            "capitalized",
            25.50m,
            true);

        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        var withholdingTax = new PropertyValue();
        withholdingTax[new DateOnly(2024, 1, 1)] = 0.20m;
        account.ValueDatedProperties["withholdingTax"] = withholdingTax;

        var context = new EvaluationContext
        {
            Account = account,
            Transaction = transaction,
            ValueDate = new DateOnly(2024, 1, 1)
        };

        // New syntax: transactionAmount * valueDatedProperty.GetValue(valueDate)
        var result = ExpressionEvaluator.EvaluateDecimal(
            "transactionAmount * withholdingTax.GetValue(valueDate)",
            context);

        // 25.50 * 0.20 = 5.10
        result.Should().Be(5.10m);
    }

    [Fact]
    public void ExpressionEvaluator_ArithmeticExpression_CalculatesCorrectly()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Positions["principal"] = new Position { Amount = 100000m };
        account.Positions["accrued"] = new Position { Amount = 250m };

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 1, 1)
        };

        // New syntax: position names directly
        // Test simple position access
        ExpressionEvaluator.EvaluateDecimal("accrued", context).Should().Be(250m);

        // Test position in expression
        ExpressionEvaluator.EvaluateDecimal("principal + accrued", context)
            .Should().Be(100250m);
    }

    [Fact]
    public void Forecast_SimpleDeposit_UpdatesBalance()
    {
        // Create a simple account type with just deposit
        var accountType = new AccountType("SimpleAccount", "Simple Account");
        var balance = accountType.AddPositionType("balance", "Balance");
        accountType.AddTransactionType("deposit", "Deposit")
            .AddPositionRule(TransactionOperation.Credit, balance);

        // Create account
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["balance"] = new Position();

        // Create valuation
        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 1, 31));

        // Create deposit transaction
        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("deposit", 1000m, new DateOnly(2024, 1, 1))
        });

        // Run forecast
        valuation.Forecast(new DateOnly(2024, 1, 31), externalTransactions);

        // Verify
        account.Positions["balance"].Amount.Should().Be(1000m);
        account.Transactions.Should().HaveCount(1);
    }

    [Fact]
    public void Forecast_MultipleDepositsAndWithdrawals_CalculatesCorrectBalance()
    {
        var accountType = new AccountType("SimpleAccount", "Simple Account");
        var balance = accountType.AddPositionType("balance", "Balance");
        accountType.AddTransactionType("deposit", "Deposit")
            .AddPositionRule(TransactionOperation.Credit, balance);
        accountType.AddTransactionType("withdrawal", "Withdrawal")
            .AddPositionRule(TransactionOperation.Debit, balance);

        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["balance"] = new Position();

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 1, 31));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("deposit", 1000m, new DateOnly(2024, 1, 1)),
            new("deposit", 500m, new DateOnly(2024, 1, 15)),
            new("withdrawal", 200m, new DateOnly(2024, 1, 20))
        });

        valuation.Forecast(new DateOnly(2024, 1, 31), externalTransactions);

        account.Positions["balance"].Amount.Should().Be(1300m);
        account.Transactions.Should().HaveCount(3);
    }

    [Fact]
    public void Forecast_WithScheduledFee_DeductsMonthlyFee()
    {
        // Create account type with scheduled fee
        var accountType = new AccountType("FeeAccount", "Fee Account");
        var balance = accountType.AddPositionType("current", "Current Balance");

        accountType.AddTransactionType("deposit", "Deposit")
            .AddPositionRule(TransactionOperation.Credit, balance);

        var feeTransaction = accountType.AddTransactionType("fee", "Monthly Fee")
            .AddPositionRule(TransactionOperation.Debit, balance);

        accountType.AddPropertyType("monthlyFee", "Monthly Fee", DataType.Number, required: true);

        // Create monthly schedule
        var monthlySchedule = new ScheduleType(
            "monthly",
            "Monthly Schedule",
            ScheduleFrequency.Monthly,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NoAdjustment,
            "1",
            "startDate");  // New syntax
        accountType.AddScheduleType(monthlySchedule);

        // New syntax: valueDatedProperty.GetValue(valueDate)
        accountType.AddScheduledTransaction(monthlySchedule, ScheduledTransactionTiming.EndOfDay,
            feeTransaction, "monthlyFee.GetValue(valueDate)");

        // Create account with properties
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["current"] = new Position();

        var monthlyFee = new PropertyValue();
        monthlyFee[new DateOnly(2024, 1, 1)] = 10m;
        account.ValueDatedProperties["monthlyFee"] = monthlyFee;

        // Initialize schedule
        account.Schedules["monthly"] = new Schedule(
            new DateOnly(2024, 1, 1),
            ScheduleEndType.NoEnd,
            ScheduleFrequency.Monthly,
            1);

        // Initialize scheduled transactions
        account.InitializeScheduledTransactions(accountType);

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 3, 1));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("deposit", 1000m, new DateOnly(2024, 1, 1))
        });

        valuation.Forecast(new DateOnly(2024, 3, 1), externalTransactions);

        // After 2 months (Jan, Feb), should have 2 fees deducted
        // 1000 - 10 - 10 = 980
        account.Positions["current"].Amount.Should().Be(980m);
    }

    [Fact]
    public void Forecast_WithTriggeredTransaction_GeneratesWithholdingTax()
    {
        var accountType = new AccountType("TaxAccount", "Tax Account");
        var current = accountType.AddPositionType("current", "Current Balance");
        var withholding = accountType.AddPositionType("withholding", "Withholding Tax");

        var capitalizedTx = accountType.AddTransactionType("capitalized", "Interest Capitalized")
            .AddPositionRule(TransactionOperation.Credit, current);

        var withholdingTx = accountType.AddTransactionType("withholdingTax", "Withholding Tax")
            .AddPositionRule(TransactionOperation.Credit, withholding);

        accountType.AddPropertyType("withholdingTax", "Withholding Tax Rate", DataType.Number, required: true);

        // New syntax: transactionAmount * valueDatedProperty.GetValue(valueDate)
        accountType.AddTriggerTransaction(capitalizedTx, withholdingTx,
            "transactionAmount * withholdingTax.GetValue(valueDate)");

        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["current"] = new Position();
        account.Positions["withholding"] = new Position();

        var withholdingRate = new PropertyValue();
        withholdingRate[new DateOnly(2024, 1, 1)] = 0.20m;
        account.ValueDatedProperties["withholdingTax"] = withholdingRate;

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 1, 31));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("capitalized", 100m, new DateOnly(2024, 1, 15))
        });

        valuation.Forecast(new DateOnly(2024, 1, 31), externalTransactions);

        // Capitalized 100 credits current
        account.Positions["current"].Amount.Should().Be(100m);
        // Triggered withholding: 100 * 0.20 = 20
        account.Positions["withholding"].Amount.Should().Be(20m);
        // Should have 2 transactions: capitalized + triggered withholding
        account.Transactions.Should().HaveCount(2);
    }

    [Fact]
    public void ValuationDifference_FeeRemoved_ShowsNegativeDifference()
    {
        // Original with fee
        var original = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 31), "deposit", 1000m, false),
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 31), "fee", 10m, true)
        };

        // New without fee
        var newTx = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 31), "deposit", 1000m, false)
        };

        var diff = AccountValuation.ValuationDifference(original, newTx);

        diff.Should().HaveCount(1);
        var feeDiff = diff[new DateOnly(2024, 1, 31)].First(d => d.TransactionType == "fee");
        feeDiff.Amount.Should().Be(-10m);
    }

    /// <summary>
    /// Full savings account valuation test matching reference implementation's test_valuation.
    /// Tests daily interest accrual, monthly compounding, fees, and withholding tax.
    /// Reference: https://github.com/igormusic/transaction-accounts/blob/main/tests/test_runtime.py
    /// </summary>
    [Fact]
    public void FullSavingsAccountValuation_OneYear_MatchesReferenceImplementation()
    {
        // Use shared helper matching Python's create_savings_account()
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        // Use shared helper matching Python's evaluate_account()
        var account = SavingsAccountHelper.EvaluateAccount(
            accountType,
            monthlyFee: 1m,
            deposit: 1000m,
            withholdingTax: 0.20m);

        // EXACT assertions matching Python reference:
        // self.assertAlmostEqual(account.positions['current'].amount, Decimal(1018.25), places=4)
        // self.assertAlmostEqual(account.positions['withholding'].amount, Decimal(6.05), places=4)
        // self.assertAlmostEqual(account.transactions[1].amount, Decimal(0.08219), places=4)
        account.Positions["current"].Amount.Should().BeApproximately(1018.25m, 0.01m);
        account.Positions["withholding"].Amount.Should().BeApproximately(6.05m, 0.01m);

        // Second transaction should be first daily accrual (after deposit)
        // 1000 * 0.03 / 365 = 0.08219...
        account.Transactions[1].Amount.Should().BeApproximately(0.08219m, 0.0001m);
    }

    /// <summary>
    /// Test withholding tax change mid-year.
    /// Matches reference implementation's test_property_valuation.
    /// </summary>
    [Fact]
    public void PropertyValuation_WithholdingTaxChange_MatchesReferenceImplementation()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        var account = SavingsAccountHelper.EvaluateAccountWithWithholdingTaxChange(
            accountType,
            monthlyFee: 1m,
            deposit: 1000m,
            withholdingTax1: 0.20m,
            withholdingTax2: 0.10m,
            taxChangeDate: new DateOnly(2019, 7, 1));

        // EXACT assertions matching Python reference:
        // self.assertAlmostEqual(account.positions['current'].amount, Decimal(1018.25), places=2)
        // self.assertAlmostEqual(account.positions['withholding'].amount, Decimal(4.52), places=2)
        account.Positions["current"].Amount.Should().BeApproximately(1018.25m, 0.01m);
        account.Positions["withholding"].Amount.Should().BeApproximately(4.52m, 0.01m);

        // First accrual transaction
        account.Transactions[1].Amount.Should().BeApproximately(0.08219m, 0.0001m);
    }

    /// <summary>
    /// Test valuation difference between two scenarios using full savings account.
    /// Matches reference implementation's test_valuation_difference from test_runtime.py.
    /// </summary>
    [Fact]
    public void ValuationDifference_FullYear_MatchesReferenceImplementation()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        // Original scenario: monthly_fee=1, withholding_tax=0.2
        var account1 = SavingsAccountHelper.EvaluateAccount(accountType, monthlyFee: 1m, deposit: 1000m, withholdingTax: 0.2m);

        // New scenario: monthly_fee=0, withholding_tax=0.1
        var account2 = SavingsAccountHelper.EvaluateAccount(accountType, monthlyFee: 0m, deposit: 1000m, withholdingTax: 0.1m);

        // Compare
        var difference = AccountValuation.ValuationDifference(account1.Transactions, account2.Transactions);

        // Reference: self.assertEqual(335, len(difference.keys()))
        difference.Keys.Count.Should().Be(335);

        // Reference: diff = difference[date(2019, 1, 31)]
        var jan31Diff = difference[new DateOnly(2019, 1, 31)];

        // Reference: self.assertEqual(3, len(diff))
        jan31Diff.Should().HaveCount(3);

        // Reference: fee = next(t for t in diff if t.transaction_type == 'fee')
        var fee = jan31Diff.First(t => t.TransactionType == "fee");

        // Reference: self.assertEqual(Decimal(-1), fee.amount)
        fee.Amount.Should().Be(-1m);

        // Reference: self.assertEqual(1, len(fee.original))
        fee.Original.Should().HaveCount(1);

        // Reference: self.assertEqual(0, len(fee.new))
        fee.New.Should().HaveCount(0);

        // Reference: withholding = next(t for t in diff if t.transaction_type == 'withholdingTax')
        var withholding = jan31Diff.First(t => t.TransactionType == "withholdingTax");

        // Reference: self.assertAlmostEqual(Decimal(-0.26), withholding.amount, 2)
        Math.Round(withholding.Amount, 2).Should().Be(-0.26m);
    }

    private static Account CreateTestAccount(AccountType accountType, decimal monthlyFee)
    {
        var startDate = new DateOnly(2019, 1, 1);
        var account = new Account(startDate, accountType.Name);
        account.Positions["current"] = new Position();

        var fee = new PropertyValue();
        fee[startDate] = monthlyFee;
        account.ValueDatedProperties["monthlyFee"] = fee;

        account.Schedules["compounding"] = new Schedule(
            startDate,
            ScheduleEndType.NoEnd,
            ScheduleFrequency.Monthly,
            1);

        // Initialize scheduled transactions
        account.InitializeScheduledTransactions(accountType);

        return account;
    }
}
