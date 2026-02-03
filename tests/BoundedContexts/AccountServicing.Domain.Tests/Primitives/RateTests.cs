using NGCP.SharedKernel.Primitives;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Primitives;

public class RateTests
{
    [Fact]
    public void Constructor_WithPercentage_StoresRate()
    {
        var rate = new Rate(new Percentage(5.5m), DayCountConvention.Actual365);

        rate.AnnualRate.Value.Should().Be(5.5m);
        rate.DayCount.Should().Be(DayCountConvention.Actual365);
    }

    [Fact]
    public void Constructor_WithDecimal_StoresRate()
    {
        var rate = new Rate(5.5m);

        rate.AnnualRate.Value.Should().Be(5.5m);
        rate.DayCount.Should().Be(DayCountConvention.Actual365);
    }

    [Fact]
    public void Zero_ReturnsZeroRate()
    {
        var zero = Rate.Zero;

        zero.AnnualRate.Value.Should().Be(0m);
    }

    [Fact]
    public void DailyFactor_Actual365_CalculatesCorrectly()
    {
        var rate = new Rate(3.65m, DayCountConvention.Actual365); // 3.65% / 365 = 0.01% per day

        rate.DailyFactor.Should().BeApproximately(0.0001m, 0.00001m);
    }

    [Fact]
    public void DailyFactor_Actual360_CalculatesCorrectly()
    {
        var rate = new Rate(3.6m, DayCountConvention.Actual360); // 3.6% / 360 = 0.01% per day

        rate.DailyFactor.Should().BeApproximately(0.0001m, 0.00001m);
    }

    [Fact]
    public void CalculateAccrual_WithDays_CalculatesCorrectly()
    {
        var rate = new Rate(5m, DayCountConvention.Actual365);
        var principal = 10000m;
        var days = 30;

        var accrual = rate.CalculateAccrual(principal, days);

        // 10000 * 0.05 * 30/365 = 41.0958...
        accrual.Should().BeApproximately(41.10m, 0.01m);
    }

    [Fact]
    public void CalculateAccrual_WithDateRange_CalculatesCorrectly()
    {
        var rate = new Rate(5m, DayCountConvention.Actual365);
        var principal = 10000m;
        var period = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31)); // 31 days

        var accrual = rate.CalculateAccrual(principal, period);

        // 10000 * 0.05 * 31/365 = 42.4657...
        accrual.Should().BeApproximately(42.47m, 0.01m);
    }

    [Fact]
    public void CalculateAccrual_Thirty360_UsesConventionDays()
    {
        var rate = new Rate(5m, DayCountConvention.Thirty360);
        var principal = 10000m;
        var period = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31)); // 30 days in 30/360

        var accrual = rate.CalculateAccrual(principal, period);

        // With 30/360: 10000 * 0.05 * 30/360 = 41.6667
        accrual.Should().BeApproximately(41.67m, 0.01m);
    }

    [Fact]
    public void CalculateAccrual_ZeroRate_ReturnsZero()
    {
        var rate = Rate.Zero;
        var principal = 10000m;
        var days = 30;

        var accrual = rate.CalculateAccrual(principal, days);

        accrual.Should().Be(0m);
    }

    [Fact]
    public void CalculateAccrual_ZeroPrincipal_ReturnsZero()
    {
        var rate = new Rate(5m);
        var principal = 0m;
        var days = 30;

        var accrual = rate.CalculateAccrual(principal, days);

        accrual.Should().Be(0m);
    }

    [Theory]
    [InlineData(5, 3, 1)]
    [InlineData(3, 5, -1)]
    [InlineData(5, 5, 0)]
    public void CompareTo_ReturnsCorrectComparison(decimal a, decimal b, int expected)
    {
        var rateA = new Rate(a);
        var rateB = new Rate(b);

        rateA.CompareTo(rateB).Should().Be(expected);
    }

    [Fact]
    public void ComparisonOperators_WorkCorrectly()
    {
        var small = new Rate(3m);
        var large = new Rate(5m);

        (small < large).Should().BeTrue();
        (large > small).Should().BeTrue();
        (small <= large).Should().BeTrue();
        (large >= small).Should().BeTrue();
    }

    [Fact]
    public void ToString_FormatsRate()
    {
        var rate = new Rate(5.5m, DayCountConvention.Actual365);

        rate.ToString().Should().Be("5.5% (Actual365)");
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var rate1 = new Rate(5m, DayCountConvention.Actual365);
        var rate2 = new Rate(5m, DayCountConvention.Actual365);

        rate1.Should().Be(rate2);
        (rate1 == rate2).Should().BeTrue();
    }

    [Fact]
    public void Equality_DifferentDayCount_AreNotEqual()
    {
        var rate1 = new Rate(5m, DayCountConvention.Actual365);
        var rate2 = new Rate(5m, DayCountConvention.Actual360);

        rate1.Should().NotBe(rate2);
    }
}
