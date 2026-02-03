using AccountServicing.Domain.Primitives;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Primitives;

public class MoneyTests
{
    [Fact]
    public void Zero_CreatesMoneyWithZeroAmount()
    {
        var money = Money.Zero("USD");

        money.Amount.Should().Be(0m);
        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Zero_DefaultsToUSD()
    {
        var money = Money.Zero();

        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Addition_SameCurrency_ReturnsSum()
    {
        var a = new Money(100m, "USD");
        var b = new Money(50m, "USD");

        var result = a + b;

        result.Amount.Should().Be(150m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Addition_DifferentCurrency_ThrowsException()
    {
        var a = new Money(100m, "USD");
        var b = new Money(50m, "EUR");

        var act = () => a + b;

        act.Should().Throw<InvalidOperationException>()
           .WithMessage("Cannot add USD and EUR");
    }

    [Fact]
    public void Subtraction_SameCurrency_ReturnsDifference()
    {
        var a = new Money(100m, "USD");
        var b = new Money(30m, "USD");

        var result = a - b;

        result.Amount.Should().Be(70m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Subtraction_DifferentCurrency_ThrowsException()
    {
        var a = new Money(100m, "USD");
        var b = new Money(30m, "EUR");

        var act = () => a - b;

        act.Should().Throw<InvalidOperationException>()
           .WithMessage("Cannot subtract USD and EUR");
    }

    [Fact]
    public void Multiplication_ReturnsProduct()
    {
        var money = new Money(100m, "USD");

        var result = money * 1.5m;

        result.Amount.Should().Be(150m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Division_ReturnsQuotient()
    {
        var money = new Money(100m, "USD");

        var result = money / 4m;

        result.Amount.Should().Be(25m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var a = new Money(100m, "USD");
        var b = new Money(100m, "USD");

        a.Should().Be(b);
        (a == b).Should().BeTrue();
    }

    [Fact]
    public void Equality_DifferentAmount_AreNotEqual()
    {
        var a = new Money(100m, "USD");
        var b = new Money(50m, "USD");

        a.Should().NotBe(b);
        (a != b).Should().BeTrue();
    }

    [Fact]
    public void Equality_DifferentCurrency_AreNotEqual()
    {
        var a = new Money(100m, "USD");
        var b = new Money(100m, "EUR");

        a.Should().NotBe(b);
    }
}
