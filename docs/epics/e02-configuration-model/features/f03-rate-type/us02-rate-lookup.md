# US02: Rate Lookup

> **Status**: Not Started
> **Parent Feature**: [F03: Rate Type](f03-rate-type.md)
> **Story Points**: 3

## User Story

**As a** interest calculation engine
**I want** to get the applicable rate for a date and balance
**So that** I can calculate interest correctly

## Description

Implement the GetRate method that finds the most recent effective date and the tier containing the specified amount.

## Acceptance Criteria

### Date Lookup
- [ ] Finds tiers for the most recent effective date <= query date
- [ ] Ignores future effective dates
- [ ] Throws if no effective date found

### Amount Lookup
- [ ] Finds tier where amount falls within FromAmount-ToAmount range
- [ ] Returns 0 for negative amounts (no applicable tier)
- [ ] Throws if positive amount has no matching tier

### Edge Cases
- [ ] Exact boundary amounts match the tier (inclusive)
- [ ] Date exactly on effective date uses that date's tiers

## Implementation

```csharp
public decimal GetRate(DateOnly valueDate, decimal amount)
{
    var tiers = GetTiersForDate(valueDate);
    var tier = tiers.FirstOrDefault(t => t.Contains(amount));

    if (tier is null)
    {
        if (amount < 0) return 0m;
        throw new InvalidOperationException(
            $"No rate tier found for amount {amount} on {valueDate} in rate type '{Name}'");
    }

    return tier.Rate;
}

private IReadOnlyList<RateTier> GetTiersForDate(DateOnly valueDate)
{
    var dateKey = valueDate.ToString("yyyy-MM-dd");
    var applicableDates = RateTiers.Keys
        .Where(d => string.Compare(d, dateKey, StringComparison.Ordinal) <= 0)
        .ToList();

    if (applicableDates.Count == 0)
        throw new InvalidOperationException(
            $"No rate tiers found for date {valueDate} in rate type '{Name}'");

    var effectiveDate = applicableDates.Max()!;
    return RateTiers[effectiveDate];
}
```

## Test Data

| Query Date | Amount | Effective Date | Expected Rate |
|------------|--------|----------------|---------------|
| 2024-06-15 | 5000 | 2024-01-01 | 0.03 |
| 2024-06-15 | 15000 | 2024-01-01 | 0.035 |
| 2024-06-15 | 150000 | 2024-01-01 | 0.04 |
| 2024-06-15 | 10000 | 2024-01-01 | 0.03 (boundary) |
| 2024-06-15 | -100 | 2024-01-01 | 0 (negative) |
| 2023-12-31 | 5000 | - | throws |

## Test Cases

```csharp
// Setup
var rateType = CreateRateType(); // with 2024-01-01 tiers

// Within tier
Assert.Equal(0.03m, rateType.GetRate(new DateOnly(2024, 6, 15), 5000m));

// Higher tier
Assert.Equal(0.035m, rateType.GetRate(new DateOnly(2024, 6, 15), 15000m));

// Boundary
Assert.Equal(0.03m, rateType.GetRate(new DateOnly(2024, 6, 15), 10000m));

// Negative amount
Assert.Equal(0m, rateType.GetRate(new DateOnly(2024, 6, 15), -100m));

// No effective date
Assert.Throws<InvalidOperationException>(() =>
    rateType.GetRate(new DateOnly(2023, 12, 31), 5000m));
```

---

*Last Updated: 2026-02-03*
