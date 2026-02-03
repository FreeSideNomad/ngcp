# US03: Tiered Fee Calculation

> **Status**: Not Started
> **Parent Feature**: [F03: Rate Type](f03-rate-type.md)
> **Story Points**: 3

## User Story

**As a** fee calculation engine
**I want** to calculate fees across multiple rate tiers
**So that** volume-based fees are calculated correctly

## Description

Implement GetFee and GetDailyFee methods for calculating fees that span multiple tiers.

## Acceptance Criteria

### GetFee Method
- [ ] Calculates fee across multiple tiers
- [ ] Each tier applies to its portion of the amount range
- [ ] Handles partial tier usage correctly
- [ ] Returns 0 when fromAmount >= toAmount

### GetDailyFee Method
- [ ] Converts monthly fee to daily based on days in month
- [ ] Uses GetFee internally
- [ ] Handles different month lengths

### Edge Cases
- [ ] Single tier covering entire range
- [ ] Amount exactly at tier boundary
- [ ] Skipped tiers (amount range doesn't overlap)

## Implementation

```csharp
public decimal GetFee(DateOnly valueDate, decimal fromAmount, decimal toAmount)
{
    var tiers = GetTiersForDate(valueDate);
    var processed = fromAmount;
    var fee = 0m;

    foreach (var tier in tiers.OrderBy(t => t.FromAmount))
    {
        if (tier.FromAmount > toAmount) break;
        if (tier.ToAmount <= processed) continue;

        var start = Math.Max(tier.FromAmount, processed);
        var end = Math.Min(tier.ToAmount, toAmount);
        var portion = end - start;

        fee += portion * tier.Rate;
        processed = end;

        if (processed >= toAmount) break;
    }

    return fee;
}

public decimal GetDailyFee(decimal users, DateOnly valueDate)
{
    var daysInMonth = DateTime.DaysInMonth(valueDate.Year, valueDate.Month);
    var monthlyFee = GetFee(valueDate, 0m, users);
    return monthlyFee / daysInMonth;
}
```

## Test Data: Tiered Fee Calculation

Given tiers:
- 0 - 10,000: 0.10% (0.001)
- 10,000 - 100,000: 0.05% (0.0005)
- 100,000 - ∞: 0.01% (0.0001)

| From | To | Calculation | Expected Fee |
|------|-----|-------------|--------------|
| 0 | 5,000 | 5000 × 0.001 | 5.00 |
| 0 | 10,000 | 10000 × 0.001 | 10.00 |
| 0 | 50,000 | 10000×0.001 + 40000×0.0005 | 30.00 |
| 5,000 | 50,000 | 5000×0.001 + 40000×0.0005 | 25.00 |
| 0 | 150,000 | 10×0.001 + 90×0.0005 + 50×0.0001 | 60.00 |

## Test Cases

```csharp
var rateType = new RateType
{
    Name = "fee",
    Label = "Transaction Fee",
    RateTiers = new Dictionary<string, List<RateTier>>
    {
        ["2024-01-01"] = [
            new RateTier { FromAmount = 0, ToAmount = 10000, Rate = 0.001m },
            new RateTier { FromAmount = 10000, ToAmount = 100000, Rate = 0.0005m },
            new RateTier { FromAmount = 100000, ToAmount = 999999999, Rate = 0.0001m }
        ]
    }
};

var date = new DateOnly(2024, 6, 15);

// Single tier
Assert.Equal(5.00m, rateType.GetFee(date, 0, 5000));

// Cross two tiers
Assert.Equal(30.00m, rateType.GetFee(date, 0, 50000));

// Partial start
Assert.Equal(25.00m, rateType.GetFee(date, 5000, 50000));

// Daily fee (June has 30 days)
Assert.Equal(1.00m, rateType.GetDailyFee(50000, date)); // 30/30
```

---

*Last Updated: 2026-02-03*
