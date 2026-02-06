using AccountServicing.Domain.Configuration;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Configuration;

public class AccountTypeTests
{
    [Fact]
    public void AccountType_Creation_SetsProperties()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        accountType.Name.Should().Be("SAVINGS");
        accountType.Label.Should().Be("Savings Account");
    }

    [Fact]
    public void AccountType_NewInstance_HasEmptyCollections()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        accountType.TransactionTypes.Should().BeEmpty();
        accountType.PositionTypes.Should().BeEmpty();
        accountType.DateTypes.Should().BeEmpty();
        accountType.RateTypes.Should().BeEmpty();
        accountType.TriggeredTransactions.Should().BeEmpty();
        accountType.ScheduleTypes.Should().BeEmpty();
        accountType.PropertyTypes.Should().BeEmpty();
        accountType.ScheduledTransactions.Should().BeEmpty();
        accountType.InstalmentType.Should().BeNull();
    }

    [Fact]
    public void AddPositionType_AddsToCollection()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        var positionType = accountType.AddPositionType("CurrentBalance", "Current Balance");

        accountType.PositionTypes.Should().HaveCount(1);
        positionType.Name.Should().Be("CurrentBalance");
        positionType.Label.Should().Be("Current Balance");
    }

    [Fact]
    public void AddTransactionType_AddsToCollection()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        var transactionType = accountType.AddTransactionType("Deposit", "Deposit", false);

        accountType.TransactionTypes.Should().HaveCount(1);
        transactionType.Name.Should().Be("Deposit");
        transactionType.Label.Should().Be("Deposit");
    }

    [Fact]
    public void AddTransactionType_WithMaximumPrecision_SetsFlag()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        var transactionType = accountType.AddTransactionType("InterestAccrual", "Interest Accrual", true);

        transactionType.MaximumPrecision.Should().BeTrue();
    }

    [Fact]
    public void AddDateType_AddsToCollection()
    {
        var accountType = new AccountType("LOAN", "Loan Account");

        var dateType = accountType.AddDateType("MaturityDate", "Maturity Date");

        accountType.DateTypes.Should().HaveCount(1);
        dateType.Name.Should().Be("MaturityDate");
    }

    [Fact]
    public void AddPropertyType_AddsToCollection()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        var propertyType = accountType.AddPropertyType("InterestRate", "Interest Rate", DataType.Number);

        accountType.PropertyTypes.Should().HaveCount(1);
        propertyType.Name.Should().Be("InterestRate");
        propertyType.DataType.Should().Be(DataType.Number);
    }

    [Fact]
    public void AddPropertyType_WithRequired_SetsFlag()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        var propertyType = accountType.AddPropertyType("AccountHolder", "Account Holder", DataType.Text, required: true);

        propertyType.Required.Should().BeTrue();
    }

    [Fact]
    public void AddRateType_AddsToCollection()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        var rateType = accountType.AddRateType("InterestRate", "Interest Rate");

        accountType.RateTypes.Should().HaveCount(1);
        accountType.RateTypes["InterestRate"].Should().BeSameAs(rateType);
    }

    [Fact]
    public void GetTransactionType_ReturnsCorrectType()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");
        accountType.AddTransactionType("Deposit", "Deposit", false);
        accountType.AddTransactionType("Withdrawal", "Withdrawal", false);

        var result = accountType.GetTransactionType("Withdrawal");

        result.Name.Should().Be("Withdrawal");
    }

    [Fact]
    public void GetRateType_ReturnsCorrectType()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");
        var interestRate = accountType.AddRateType("InterestRate", "Interest Rate");
        accountType.AddRateType("FeeRate", "Fee Rate");

        var result = accountType.GetRateType("InterestRate");

        result.Should().BeSameAs(interestRate);
    }

    [Fact]
    public void AddTriggerTransaction_AddsToCollection()
    {
        var accountType = new AccountType("LOAN", "Loan Account");
        var deposit = accountType.AddTransactionType("Deposit", "Deposit", false);
        var interestAccrual = accountType.AddTransactionType("InterestAccrual", "Interest Accrual", true);

        accountType.AddTriggerTransaction(deposit, interestAccrual, "amount * 0.05");

        accountType.TriggeredTransactions.Should().HaveCount(1);
        accountType.TriggeredTransactions[0].TriggerTransactionTypeName.Should().Be("Deposit");
        accountType.TriggeredTransactions[0].GeneratedTransactionType.Should().Be("InterestAccrual");
    }

    [Fact]
    public void GetTriggerTransaction_ReturnsCorrectTrigger()
    {
        var accountType = new AccountType("LOAN", "Loan Account");
        var deposit = accountType.AddTransactionType("Deposit", "Deposit", false);
        var interestAccrual = accountType.AddTransactionType("InterestAccrual", "Interest Accrual", true);
        accountType.AddTriggerTransaction(deposit, interestAccrual, "amount * 0.05");

        var result = accountType.GetTriggerTransaction("Deposit");

        result.Should().NotBeNull();
        result!.GeneratedTransactionType.Should().Be("InterestAccrual");
    }

    [Fact]
    public void GetTriggerTransaction_NonExisting_ReturnsNull()
    {
        var accountType = new AccountType("SAVINGS", "Savings Account");

        var result = accountType.GetTriggerTransaction("NonExisting");

        result.Should().BeNull();
    }

    [Fact]
    public void AddScheduleType_AddsToCollection()
    {
        var accountType = new AccountType("LOAN", "Loan Account");
        var scheduleType = new ScheduleType(
            "MonthlyPayment",
            "Monthly Payment",
            ScheduleFrequency.Monthly,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NextWorkingDay,
            "1",
            "startDate");

        accountType.AddScheduleType(scheduleType);

        accountType.ScheduleTypes.Should().HaveCount(1);
    }

    [Fact]
    public void AddScheduledTransaction_AddsToCollection()
    {
        var accountType = new AccountType("LOAN", "Loan Account");
        var scheduleType = new ScheduleType(
            "MonthlyPayment",
            "Monthly Payment",
            ScheduleFrequency.Monthly,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NextWorkingDay,
            "1",
            "startDate");
        accountType.AddScheduleType(scheduleType);
        var interestAccrual = accountType.AddTransactionType("InterestAccrual", "Interest Accrual", true);

        accountType.AddScheduledTransaction(scheduleType, ScheduledTransactionTiming.EndOfDay, interestAccrual, "balance * rate");

        accountType.ScheduledTransactions.Should().HaveCount(1);
        accountType.ScheduledTransactions[0].ScheduleName.Should().Be("MonthlyPayment");
        accountType.ScheduledTransactions[0].Timing.Should().Be(ScheduledTransactionTiming.EndOfDay);
    }

    [Fact]
    public void AddInstalmentType_SetsInstalmentType()
    {
        var accountType = new AccountType("LOAN", "Loan Account");

        accountType.AddInstalmentType(
            "MonthlyInstalment",
            "Monthly Instalment",
            ScheduledTransactionTiming.EndOfDay,
            "Payment",
            "instalmentAmount",
            "Principal",
            "MaturityDate",
            "MonthlyPayment");

        accountType.InstalmentType.Should().NotBeNull();
        accountType.InstalmentType!.Name.Should().Be("MonthlyInstalment");
        accountType.InstalmentType.SolveForZeroPosition.Should().Be("Principal");
    }
}
