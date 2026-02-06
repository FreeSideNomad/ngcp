using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using AccountServicing.Domain.Tests.Helpers;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Integration;

/// <summary>
/// Integration tests for savings account configuration and basic operations.
/// Note: Full valuation tests require a complete expression engine (like Flee)
/// to evaluate complex expressions like "account.current * rate / 365".
/// </summary>

public class SavingsAccountTests
{
    [Fact]
    public void CreateSavingsAccountType_HasCorrectPositionTypes()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        accountType.PositionTypes.Should().HaveCount(3);
        accountType.PositionTypes.Should().Contain(p => p.Name == "current");
        accountType.PositionTypes.Should().Contain(p => p.Name == "accrued");
        accountType.PositionTypes.Should().Contain(p => p.Name == "withholding");
    }

    [Fact]
    public void CreateSavingsAccountType_HasCorrectTransactionTypes()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        accountType.TransactionTypes.Should().HaveCount(5);
        accountType.TransactionTypes.Should().Contain(t => t.Name == "deposit");
        accountType.TransactionTypes.Should().Contain(t => t.Name == "fee");
        accountType.TransactionTypes.Should().Contain(t => t.Name == "interestAccrued");
        accountType.TransactionTypes.Should().Contain(t => t.Name == "capitalized");
        accountType.TransactionTypes.Should().Contain(t => t.Name == "withholdingTax");
    }

    [Fact]
    public void CreateSavingsAccountType_HasCorrectScheduleTypes()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        accountType.ScheduleTypes.Should().HaveCount(2);
        accountType.ScheduleTypes.Should().Contain(s => s.Name == "accrual");
        accountType.ScheduleTypes.Should().Contain(s => s.Name == "compounding");
    }

    [Fact]
    public void CreateSavingsAccountType_HasCorrectRateType()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        accountType.RateTypes.Should().ContainKey("interest");
        var interestRate = accountType.GetRateType("interest");

        var testDate = new DateOnly(2019, 6, 1);
        // Test rates for amounts within valid tiers
        // Note: The Python reference has tiers at 10000, 100000, and 50000.
        // The third tier (50000) creates an invalid range (from=100000 to=50000)
        // but it doesn't affect the savings account test which stays under 10000.
        interestRate.GetRate(testDate, 5000m).Should().Be(0.03m);     // 0-10000 tier
        interestRate.GetRate(testDate, 50000m).Should().Be(0.035m);   // 10000-100000 tier
        interestRate.GetRate(testDate, 99999m).Should().Be(0.035m);   // Still in 10000-100000 tier
    }

    [Fact]
    public void CreateSavingsAccountType_HasCorrectTriggeredTransaction()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        accountType.TriggeredTransactions.Should().HaveCount(1);
        var trigger = accountType.GetTriggerTransaction("capitalized");
        trigger.Should().NotBeNull();
        trigger!.GeneratedTransactionType.Should().Be("withholdingTax");
    }

    [Fact]
    public void CreateSavingsAccountType_HasCorrectScheduledTransactions()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        accountType.ScheduledTransactions.Should().HaveCount(3);
    }

    [Fact]
    public void CreateSavingsAccountType_DepositTransaction_HasCorrectPositionRules()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        var deposit = accountType.GetTransactionType("deposit");
        deposit.PositionRules.Should().HaveCount(1);
        deposit.PositionRules[0].Operation.Should().Be(TransactionOperation.Credit);
        deposit.PositionRules[0].PositionTypeName.Should().Be("current");
    }

    [Fact]
    public void CreateSavingsAccountType_InterestAccruedTransaction_HasMaximumPrecision()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        var interestAccrued = accountType.GetTransactionType("interestAccrued");
        interestAccrued.MaximumPrecision.Should().BeTrue();
    }

    [Fact]
    public void CreateSavingsAccountType_CapitalizedTransaction_HasMultiplePositionRules()
    {
        var accountType = SavingsAccountHelper.CreateSavingsAccountType();

        var capitalized = accountType.GetTransactionType("capitalized");
        capitalized.PositionRules.Should().HaveCount(2);
        capitalized.PositionRules.Should().Contain(r =>
            r.Operation == TransactionOperation.Credit && r.PositionTypeName == "current");
        capitalized.PositionRules.Should().Contain(r =>
            r.Operation == TransactionOperation.Debit && r.PositionTypeName == "accrued");
    }

    [Fact]
    public void EuroCalendar_HasCorrectHolidays()
    {
        var calendar = SavingsAccountHelper.CreateEuroCalendar();

        calendar.Name.Should().Be("Euro Calendar");
        calendar.IsDefault.Should().BeTrue();
        calendar.Holidays.Should().HaveCount(10);
    }

    [Fact]
    public void EuroCalendar_EasterFriday_IsNotBusinessDay()
    {
        var calendar = SavingsAccountHelper.CreateEuroCalendar();

        calendar.IsBusinessDay(new DateOnly(2019, 4, 19)).Should().BeFalse();
    }

    [Fact]
    public void EuroCalendar_LongWeekend_NavigatesCorrectly()
    {
        var calendar = SavingsAccountHelper.CreateEuroCalendar();

        // 2019 Easter: Friday April 19 - Monday April 22
        calendar.IsBusinessDay(new DateOnly(2019, 4, 18)).Should().BeTrue();  // Thursday
        calendar.IsBusinessDay(new DateOnly(2019, 4, 19)).Should().BeFalse(); // Good Friday
        calendar.IsBusinessDay(new DateOnly(2019, 4, 20)).Should().BeFalse(); // Saturday
        calendar.IsBusinessDay(new DateOnly(2019, 4, 21)).Should().BeFalse(); // Sunday
        calendar.IsBusinessDay(new DateOnly(2019, 4, 22)).Should().BeFalse(); // Easter Monday
        calendar.IsBusinessDay(new DateOnly(2019, 4, 23)).Should().BeTrue();  // Tuesday

        calendar.GetNextBusinessDay(new DateOnly(2019, 4, 19))
            .Should().Be(new DateOnly(2019, 4, 23));
        calendar.GetPreviousBusinessDay(new DateOnly(2019, 4, 22))
            .Should().Be(new DateOnly(2019, 4, 18));
    }
}
