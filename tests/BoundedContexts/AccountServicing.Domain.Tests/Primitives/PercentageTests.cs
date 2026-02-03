using NGCP.SharedKernel.Primitives;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Primitives;

public class PercentageTests
{
    [Fact]
    public void Constructor_StoresValue()
    {
        var percentage = new Percentage(5.5m);

        percentage.Value.Should().Be(5.5m);
    }

    [Fact]
    public void Zero_ReturnsZeroPercentage()
    {
        var zero = Percentage.Zero;

        zero.Value.Should().Be(0m);
    }

    [Fact]
    public void FromFraction_ConvertsToPercentage()
    {
        var percentage = Percentage.FromFraction(0.055m);

        percentage.Value.Should().Be(5.5m);
    }

    [Fact]
    public void ToFraction_ReturnsDecimalFraction()
    {
        var percentage = new Percentage(5.5m);

        percentage.ToFraction().Should().Be(0.055m);
    }

    [Fact]
    public void Addition_ReturnsSum()
    {
        var a = new Percentage(5m);
        var b = new Percentage(3m);

        var result = a + b;

        result.Value.Should().Be(8m);
    }

    [Fact]
    public void Subtraction_ReturnsDifference()
    {
        var a = new Percentage(5m);
        var b = new Percentage(3m);

        var result = a - b;

        result.Value.Should().Be(2m);
    }

    [Fact]
    public void Multiplication_ReturnsProduct()
    {
        var percentage = new Percentage(5m);

        var result = percentage * 2m;

        result.Value.Should().Be(10m);
    }

    [Fact]
    public void Division_ReturnsQuotient()
    {
        var percentage = new Percentage(10m);

        var result = percentage / 2m;

        result.Value.Should().Be(5m);
    }

    [Fact]
    public void ApplyTo_CalculatesPercentageOfAmount()
    {
        var percentage = new Percentage(5m);

        var result = percentage.ApplyTo(1000m);

        result.Should().Be(50m);
    }

    [Fact]
    public void ApplyTo_ZeroPercent_ReturnsZero()
    {
        var percentage = Percentage.Zero;

        var result = percentage.ApplyTo(1000m);

        result.Should().Be(0m);
    }

    [Theory]
    [InlineData(5, 3, 1)]
    [InlineData(3, 5, -1)]
    [InlineData(5, 5, 0)]
    public void CompareTo_ReturnsCorrectComparison(decimal a, decimal b, int expected)
    {
        var pctA = new Percentage(a);
        var pctB = new Percentage(b);

        pctA.CompareTo(pctB).Should().Be(expected);
    }

    [Fact]
    public void ComparisonOperators_WorkCorrectly()
    {
        var small = new Percentage(3m);
        var large = new Percentage(5m);

        (small < large).Should().BeTrue();
        (large > small).Should().BeTrue();
        (small <= large).Should().BeTrue();
        (large >= small).Should().BeTrue();
        // Test equality with same value but different instances
        var equalToSmall = new Percentage(3m);
        (small <= equalToSmall).Should().BeTrue();
        (small >= equalToSmall).Should().BeTrue();
    }

    [Fact]
    public void ToString_FormatsAsPercentage()
    {
        var percentage = new Percentage(5.5m);

        percentage.ToString().Should().Be("5.5%");
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var a = new Percentage(5m);
        var b = new Percentage(5m);

        a.Should().Be(b);
        (a == b).Should().BeTrue();
    }
}
