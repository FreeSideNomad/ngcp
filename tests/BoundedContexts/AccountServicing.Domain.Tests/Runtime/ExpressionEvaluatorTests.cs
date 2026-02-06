using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class ExpressionEvaluatorTests
{
    [Fact]
    public void SimplePositionAccess_ReturnsCorrectValue()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Positions["principal"] = new Position { Amount = 100000m };

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 1, 1)
        };

        var result = ExpressionEvaluator.EvaluateDecimal("principal", context);
        result.Should().Be(100000m);
    }

    [Fact]
    public void SimpleArithmetic_DivisionBy365_ReturnsCorrectValue()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Positions["principal"] = new Position { Amount = 100000m };

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 1, 1)
        };

        var result = ExpressionEvaluator.EvaluateDecimal("principal / 365", context);
        result.Should().BeApproximately(273.97m, 0.01m);
    }

    [Fact]
    public void RateTypeAccess_GetRate_ReturnsCorrectValue()
    {
        var accountType = new AccountType("TEST", "Test");
        var interestRate = accountType.AddRateType("interest", "Interest");
        interestRate.AddTier(new DateOnly(2024, 1, 1), 2000000m, 0.03m);

        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Positions["principal"] = new Position { Amount = 100000m };

        var context = new EvaluationContext
        {
            Account = account,
            AccountType = accountType,
            ValueDate = new DateOnly(2024, 1, 15)
        };

        var result = ExpressionEvaluator.EvaluateDecimal("interest.GetRate(valueDate, principal)", context);
        result.Should().Be(0.03m);
    }

    [Fact]
    public void FullInterestExpression_ReturnsCorrectValue()
    {
        var accountType = new AccountType("TEST", "Test");
        var interestRate = accountType.AddRateType("interest", "Interest");
        interestRate.AddTier(new DateOnly(2024, 1, 1), 2000000m, 0.03m);

        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Positions["principal"] = new Position { Amount = 100000m };

        var context = new EvaluationContext
        {
            Account = account,
            AccountType = accountType,
            ValueDate = new DateOnly(2024, 1, 15)
        };

        // principal * interest.GetRate(valueDate, principal) / 365
        // 100000 * 0.03 / 365 = 8.2191...
        var result = ExpressionEvaluator.EvaluateDecimal(
            "principal * interest.GetRate(valueDate, principal) / 365", context);
        result.Should().BeApproximately(8.22m, 0.01m);
    }

    [Fact]
    public void RegularPropertyAccess_ReturnsCorrectValue()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "TEST");
        account.Properties["advance"] = 500000m;

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 1, 1)
        };

        var result = ExpressionEvaluator.EvaluateDecimal("advance", context);
        result.Should().Be(500000m);
    }

    [Fact]
    public void StartDateVariable_ReturnsAccountStartDate()
    {
        var account = new Account(new DateOnly(2024, 3, 15), "TEST");

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 6, 1)
        };

        var result = ExpressionEvaluator.EvaluateDate("startDate", context);
        result.Should().Be(new DateOnly(2024, 3, 15));
    }

    [Fact]
    public void DateAddMonths_ReturnsCorrectDate()
    {
        var account = new Account(new DateOnly(2024, 3, 15), "TEST");

        var context = new EvaluationContext
        {
            Account = account,
            ValueDate = new DateOnly(2024, 6, 1)
        };

        var result = ExpressionEvaluator.EvaluateDate("startDate.AddMonths(1)", context);
        result.Should().Be(new DateOnly(2024, 4, 15));
    }
}
