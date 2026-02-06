using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using AccountServicing.Domain.Tests.Helpers;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Integration;

/// <summary>
/// Integration tests for loan account configuration, forecasting, and instalment solving.
/// Based on: https://github.com/igormusic/transaction-accounts/blob/main/tests/test_loanGiven.py
/// </summary>
public class LoanAccountTests
{
    [Fact]
    public void CreateLoanAccountType_HasCorrectPositionTypes()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        accountType.PositionTypes.Should().HaveCount(5);
        accountType.PositionTypes.Should().Contain(p => p.Name == "principal");
        accountType.PositionTypes.Should().Contain(p => p.Name == "accrued");
        accountType.PositionTypes.Should().Contain(p => p.Name == "interest_capitalized");
        accountType.PositionTypes.Should().Contain(p => p.Name == "conversion_interest");
        accountType.PositionTypes.Should().Contain(p => p.Name == "early_redemption_fee");
    }

    [Fact]
    public void CreateLoanAccountType_HasCorrectTransactionTypes()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        accountType.TransactionTypes.Should().HaveCount(8);
        accountType.TransactionTypes.Should().Contain(t => t.Name == "interestAccrued");
        accountType.TransactionTypes.Should().Contain(t => t.Name == "interestCapitalized");
        accountType.TransactionTypes.Should().Contain(t => t.Name == "redemption");
        accountType.TransactionTypes.Should().Contain(t => t.Name == "advance");
    }

    [Fact]
    public void CreateLoanAccountType_HasCorrectScheduleTypes()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        accountType.ScheduleTypes.Should().HaveCount(4);
        accountType.ScheduleTypes.Should().Contain(s => s.Name == "accrual");
        accountType.ScheduleTypes.Should().Contain(s => s.Name == "interest");
        accountType.ScheduleTypes.Should().Contain(s => s.Name == "redemption");
        accountType.ScheduleTypes.Should().Contain(s => s.Name == "advance");
    }

    [Fact]
    public void CreateLoanAccountType_HasInstalmentType()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        accountType.InstalmentType.Should().NotBeNull();
        accountType.InstalmentType!.Name.Should().Be("payments");
        accountType.InstalmentType.SolveForZeroPosition.Should().Be("principal");
        accountType.InstalmentType.SolveForDate.Should().Be("end_date");
        accountType.InstalmentType.ScheduleName.Should().Be("redemption");
    }

    [Fact]
    public void CreateLoanAccountType_HasCorrectRateTable()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        accountType.RateTypes.Should().ContainKey("interest");
        var interestRate = accountType.GetRateType("interest");

        var testDate = new DateOnly(2013, 3, 8);
        interestRate.GetRate(testDate, 624000m).Should().Be(0.0304m);
        interestRate.GetRate(testDate, 5000000m).Should().Be(0.025m);
    }

    [Fact]
    public void CreateLoanAccount_InitializesCorrectly()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();
        var startDate = new DateOnly(2013, 3, 8);

        var (account, endDate) = LoanAccountHelper.CreateLoanAccount(accountType, startDate, 624000m);

        account.Should().NotBeNull();
        account.StartDate.Should().Be(startDate);
        endDate.Should().Be(startDate.AddYears(25));

        account.Positions.Should().HaveCount(5);
        account.Dates["end_date"].Should().Be(endDate);
        account.Properties["advance"].Should().Be(624000m);
        account.Schedules.Should().HaveCount(4);
        account.Instalments.Should().NotBeEmpty();
    }

    /// <summary>
    /// Test loan forecast over 25 years matching reference test_forecast.
    /// Reference values: principal ≈ 1333778.93, interest_capitalized ≈ 709778.93
    /// </summary>
    [Fact]
    public void LoanForecast_25Years_MatchesReferenceValues()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();
        var startDate = new DateOnly(2013, 3, 8);
        var (account, endDate) = LoanAccountHelper.CreateLoanAccount(accountType, startDate, 624000m);

        var valuation = new AccountValuation(account, accountType, endDate, trace: false);

        // Forecast to end date + 1 day (as in reference)
        valuation.Forecast(endDate.AddDays(1), new Dictionary<DateOnly, List<ExternalTransaction>>());

        // Verify positions match reference (with tolerance for calculation differences)
        // Reference: principal ≈ 1333778.93
        account.Positions["principal"].Amount.Should().Be(1333778.93m);

        // Reference: interest_capitalized ≈ 709778.93
        account.Positions["interest_capitalized"].Amount.Should().Be(709778.93m);

        // Accrued should be near zero (just one day's worth)
        Math.Round(account.Positions["accrued"].Amount,2).Should().Be(0m);
    }

    /// <summary>
    /// Test instalment solver matching reference test_installments.
    /// Reference: payment ≈ 2964.37
    /// </summary>
    [Fact]
    public void SolveInstalment_25YearLoan_FindsCorrectPayment()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();
        var startDate = new DateOnly(2013, 3, 8);
        var (account, endDate) = LoanAccountHelper.CreateLoanAccount(accountType, startDate, 624000m);

        var valuation = new AccountValuation(account, accountType, endDate, trace: false);

        var payment = valuation.SolveInstalment();

        // Reference: payment ≈ 2964.37
        payment.Should().Be(2964.37m);

        // All instalments should now have the calculated amount
        account.Instalments.Values.Where(i => !i.IsFixed).Should().AllSatisfy(i =>
        {
            i.Amount.Should().Be(payment);
        });
    }

    [Fact]
    public void LoanWithFixedInstalment_RespectsFixedAmounts()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();
        var startDate = new DateOnly(2013, 3, 8);
        var (account, endDate) = LoanAccountHelper.CreateLoanAccount(accountType, startDate, 100000m);

        // Set first instalment as fixed
        var firstKey = account.Instalments.Keys.First();
        account.Instalments[firstKey] = new Instalment(5000m, isFixed: true);

        account.ApplyCalculatedInstalment(1000m);

        // Fixed instalment should remain unchanged
        account.Instalments[firstKey].Amount.Should().Be(5000m);

        // Non-fixed instalments should have the calculated amount
        var nonFixedInstalments = account.Instalments.Where(kvp => !kvp.Value.IsFixed).ToList();
        nonFixedInstalments.Should().AllSatisfy(kvp =>
        {
            kvp.Value.Amount.Should().Be(1000m);
        });
    }

    [Fact]
    public void InterestAccruedTransaction_HasMaximumPrecision()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        var interestAccrued = accountType.GetTransactionType("interestAccrued");

        interestAccrued.MaximumPrecision.Should().BeTrue();
    }

    [Fact]
    public void InterestCapitalizedTransaction_AffectsMultiplePositions()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        var interestCapitalized = accountType.GetTransactionType("interestCapitalized");

        interestCapitalized.PositionRules.Should().HaveCount(3);
        interestCapitalized.PositionRules.Should().Contain(r =>
            r.Operation == TransactionOperation.Credit && r.PositionTypeName == "interest_capitalized");
        interestCapitalized.PositionRules.Should().Contain(r =>
            r.Operation == TransactionOperation.Debit && r.PositionTypeName == "accrued");
        interestCapitalized.PositionRules.Should().Contain(r =>
            r.Operation == TransactionOperation.Credit && r.PositionTypeName == "principal");
    }

    [Fact]
    public void RedemptionTransaction_DebitsPrincipal()
    {
        var accountType = LoanAccountHelper.CreateLoanAccountType();

        var redemption = accountType.GetTransactionType("redemption");

        redemption.PositionRules.Should().HaveCount(1);
        redemption.PositionRules[0].Operation.Should().Be(TransactionOperation.Debit);
        redemption.PositionRules[0].PositionTypeName.Should().Be("principal");
    }
}
