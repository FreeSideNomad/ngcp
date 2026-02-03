# F03: Rate Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `RateType` configuration class that defines date-effective tiered rates. Rate types support lookups by date and amount for tiered interest and fee calculations.

## Goals

1. Support date-effective rate structures
2. Enable tiered rate lookups by amount
3. Calculate fees across multiple tiers
4. Provide daily fee calculation from monthly rates

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Rate Type Definition](us01-rate-type-definition.md) | Define rate type with tiers | P0 | Not Started |
| [US02: Rate Lookup](us02-rate-lookup.md) | Get rate for date and amount | P0 | Not Started |
| [US03: Tiered Fee Calculation](us03-tiered-fee-calculation.md) | Calculate fees across tiers | P0 | Not Started |

## Technical Design

### Type Definition

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed class RateType
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public Dictionary<string, List<RateTier>> RateTiers { get; init; } = new();

    public decimal GetRate(DateOnly valueDate, decimal amount);
    public decimal GetFee(DateOnly valueDate, decimal fromAmount, decimal toAmount);
    public decimal GetDailyFee(decimal users, DateOnly valueDate);
}
```

### Date-Effective Tiers

Rate tiers are keyed by effective date string (YYYY-MM-DD):

```yaml
rate_tiers:
  "2024-01-01":
    - from_amount: 0
      to_amount: 10000
      rate: 0.03
    - from_amount: 10000
      to_amount: 100000
      rate: 0.035
  "2024-07-01":  # New rates from July
    - from_amount: 0
      to_amount: 10000
      rate: 0.032
```

## Business Context

### Rate Lookup

For a given date and amount:
1. Find the most recent effective date <= query date
2. Find the tier that contains the amount
3. Return the tier's rate

### Tiered Fee Calculation

For volume-based fees, calculate across multiple tiers:
- Example: 0.1% on first $10K, 0.05% on $10K-$100K
- A $50K volume would pay: $10K × 0.1% + $40K × 0.05%

## Acceptance Criteria

- [ ] RateType stores tiers by effective date
- [ ] GetRate finds correct tier for date and amount
- [ ] GetFee calculates across multiple tiers
- [ ] GetDailyFee converts monthly fee to daily
- [ ] Throws if no tier found for amount

---

*Last Updated: 2026-02-03*
