using AccountServicing.Domain.Configuration;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Configuration;

public class RateTypeTests
{
    [Fact]
    public void RateType_Creation_SetsProperties()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");

        rateType.Name.Should().Be("InterestRate");
        rateType.Label.Should().Be("Interest Rate");
        rateType.RateTiers.Should().BeEmpty();
    }

    [Fact]
    public void AddTier_AddsTierToCollection()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 1, 1);

        rateType.AddTier(valueDate, 10000m, 0.03m);

        rateType.RateTiers.Should().HaveCount(1);
    }

    [Fact]
    public void AddTier_MultipleTiersSameDate_AddsBothTiers()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 1, 1);

        rateType.AddTier(valueDate, 10000m, 0.03m);
        rateType.AddTier(valueDate, 50000m, 0.035m);

        rateType.RateTiers["2024-01-01"].Should().HaveCount(2);
    }

    [Fact]
    public void GetRate_SingleTier_ReturnsCorrectRate()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 1, 1);
        rateType.AddTier(valueDate, 100000m, 0.05m);

        var rate = rateType.GetRate(valueDate, 5000m);

        rate.Should().Be(0.05m);
    }

    [Fact]
    public void GetRate_TieredRates_ReturnsCorrectTier()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 1, 1);
        rateType.AddTier(valueDate, 10000m, 0.03m);   // 0 - 10,000: 3%
        rateType.AddTier(valueDate, 50000m, 0.035m);  // 10,000 - 50,000: 3.5%
        rateType.AddTier(valueDate, 100000m, 0.04m); // 50,000 - 100,000: 4%

        rateType.GetRate(valueDate, 5000m).Should().Be(0.03m);
        rateType.GetRate(valueDate, 25000m).Should().Be(0.035m);
        rateType.GetRate(valueDate, 75000m).Should().Be(0.04m);
    }

    [Fact]
    public void GetRate_NegativeAmount_ReturnsZero()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 1, 1);
        rateType.AddTier(valueDate, 100000m, 0.05m);

        var rate = rateType.GetRate(valueDate, -5000m);

        rate.Should().Be(0m);
    }

    [Fact]
    public void GetRate_UsesEarlierDateWhenExactDateNotFound()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var jan1 = new DateOnly(2024, 1, 1);
        rateType.AddTier(jan1, 100000m, 0.05m);

        var rate = rateType.GetRate(new DateOnly(2024, 3, 15), 5000m);

        rate.Should().Be(0.05m);
    }

    [Fact]
    public void GetRate_NoTiersBeforeDate_ThrowsException()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 6, 1);
        rateType.AddTier(valueDate, 100000m, 0.05m);

        var action = () => rateType.GetRate(new DateOnly(2024, 1, 1), 5000m);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void GetRate_AmountOutOfRange_ThrowsException()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 1, 1);
        rateType.AddTier(valueDate, 10000m, 0.03m);

        var action = () => rateType.GetRate(valueDate, 50000m);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void GetMaxToAmount_ReturnsMaximumToAmount()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");
        var valueDate = new DateOnly(2024, 1, 1);
        rateType.AddTier(valueDate, 10000m, 0.03m);
        rateType.AddTier(valueDate, 50000m, 0.035m);
        rateType.AddTier(valueDate, 100000m, 0.04m);

        var maxToAmount = rateType.GetMaxToAmount(valueDate);

        maxToAmount.Should().Be(100000m);
    }

    [Fact]
    public void GetMaxToAmount_NoTiers_ReturnsZero()
    {
        var rateType = new RateType("InterestRate", "Interest Rate");

        var maxToAmount = rateType.GetMaxToAmount(new DateOnly(2024, 1, 1));

        maxToAmount.Should().Be(0m);
    }

    [Fact]
    public void GetFee_SingleTier_CalculatesCorrectly()
    {
        var rateType = new RateType("FeeRate", "Fee Rate");
        var valueDate = new DateOnly(2024, 1, 1);
        rateType.AddTier(valueDate, 100m, 10m); // $10 per unit

        var fee = rateType.GetFee(valueDate, 0m, 5m);

        fee.Should().Be(50m); // 5 units * $10
    }

    [Fact]
    public void GetFee_TieredRates_CalculatesCorrectly()
    {
        var rateType = new RateType("FeeRate", "Fee Rate");
        var valueDate = new DateOnly(2024, 1, 1);
        rateType.AddTier(valueDate, 10m, 5m);   // 0-10: $5/unit
        rateType.AddTier(valueDate, 50m, 3m);   // 10-50: $3/unit

        // Calculate fee for 0 to 25 units
        // First 10 at $5 = $50
        // Next 15 at $3 = $45
        // Total = $95
        var fee = rateType.GetFee(valueDate, 0m, 25m);

        fee.Should().Be(95m);
    }

    [Fact]
    public void GetDailyFee_CalculatesCorrectly()
    {
        var rateType = new RateType("UserFee", "User Fee");
        var valueDate = new DateOnly(2024, 1, 15); // January has 31 days
        rateType.AddTier(valueDate, 100m, 100m); // $100/user/month

        var dailyFee = rateType.GetDailyFee(10m, valueDate); // 10 users

        // 10 users * $100 = $1000/month / 31 days
        dailyFee.Should().Be(1000m / 31m);
    }

    /// <summary>
    /// Matches reference implementation's test_get_fee_success from test_rate_type.py.
    /// Tiers: 0-10: $0/unit, 10-100: $5/unit, 100-1000: $4/unit, 1000-1000000: $3/unit
    /// </summary>
    [Fact]
    public void GetFee_TieredRates_MatchesReferenceImplementation()
    {
        var valueDate = new DateOnly(2019, 1, 1);
        var paymentRates = new RateType("payments", "Wire Payment Tier Rates");
        paymentRates.AddTier(valueDate, 10m, 0m);
        paymentRates.AddTier(valueDate, 100m, 5m);
        paymentRates.AddTier(valueDate, 1000m, 4m);
        paymentRates.AddTier(valueDate, 1000000m, 3m);

        // Reference: self.assertEqual(self.payment_rates.get_fee(self.value_date, Decimal(0), Decimal(5)), Decimal(0))
        paymentRates.GetFee(valueDate, 0m, 5m).Should().Be(0m);

        // Reference: self.assertEqual(self.payment_rates.get_fee(self.value_date, Decimal(5), Decimal(15)), Decimal(25))
        // 5 to 10: 5 units at $0 = 0, 10 to 15: 5 units at $5 = 25
        paymentRates.GetFee(valueDate, 5m, 15m).Should().Be(25m);

        // Reference: self.assertEqual(self.payment_rates.get_fee(self.value_date, Decimal(15), Decimal(55)), Decimal(200))
        // 15 to 55: 40 units at $5 = 200
        paymentRates.GetFee(valueDate, 15m, 55m).Should().Be(200m);

        // Reference: self.assertEqual(self.payment_rates.get_fee(self.value_date, Decimal(55), Decimal(1005)), Decimal(3840))
        // 55 to 100: 45 units at $5 = 225
        // 100 to 1000: 900 units at $4 = 3600
        // 1000 to 1005: 5 units at $3 = 15
        // Total = 225 + 3600 + 15 = 3840
        paymentRates.GetFee(valueDate, 55m, 1005m).Should().Be(3840m);
    }

    /// <summary>
    /// Matches reference implementation's test_get_daily_fee from test_rate_type.py.
    /// Tiers: 0-3: $30/user/month, 3-10: $25/user/month, 10-1000: $10/user/month
    /// </summary>
    [Fact]
    public void GetDailyFee_TieredRates_MatchesReferenceImplementation()
    {
        var setupDate = new DateOnly(2019, 1, 1);
        var rtUsers = new RateType("userRates", "test");
        rtUsers.AddTier(setupDate, 3m, 30m);
        rtUsers.AddTier(setupDate, 10m, 25m);
        rtUsers.AddTier(setupDate, 1000m, 10m);

        var valueDate = new DateOnly(2020, 4, 20); // April has 30 days

        // Reference: self.assertEqual(rt_users.get_daily_fee(Decimal(1), value_date), Decimal(1))
        // 1 user * $30/month / 30 days = 1
        rtUsers.GetDailyFee(1m, valueDate).Should().Be(1m);

        // Reference: self.assertEqual(rt_users.get_daily_fee(Decimal(5), value_date), Decimal(3 * 30 + 2 * 25) / (Decimal(30)))
        // (3 * 30 + 2 * 25) / 30 = 140 / 30
        rtUsers.GetDailyFee(5m, valueDate).Should().Be((3m * 30m + 2m * 25m) / 30m);

        // Reference: self.assertEqual(rt_users.get_daily_fee(Decimal(12), value_date), Decimal(3 * 30 + 7 * 25 + 2 * 10) / Decimal(30))
        // (3 * 30 + 7 * 25 + 2 * 10) / 30 = 285 / 30
        rtUsers.GetDailyFee(12m, valueDate).Should().Be((3m * 30m + 7m * 25m + 2m * 10m) / 30m);
    }
}
