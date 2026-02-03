# US03: Money Rounding

> **Status**: Not Started
> **Parent Feature**: [F01: Money Type](f01-money-type.md)
> **Story Points**: 2

## User Story

**As a** domain developer
**I want** to round Money values using financial conventions
**So that** calculated amounts are rounded correctly for posting

## Description

Implement rounding methods for Money that use banker's rounding (MidpointRounding.ToEven) to minimize cumulative rounding bias in financial calculations.

## Acceptance Criteria

### Round to Default (2 decimal places)
- [ ] `Money(100.125).Round()` returns `Money(100.12)` (banker's rounding)
- [ ] `Money(100.135).Round()` returns `Money(100.14)` (banker's rounding)
- [ ] `Money(100.145).Round()` returns `Money(100.14)` (banker's rounding)
- [ ] `Money(100.155).Round()` returns `Money(100.16)` (banker's rounding)

### Round to Specified Decimal Places
- [ ] `Money(100.1234).Round(2)` returns `Money(100.12)`
- [ ] `Money(100.1234).Round(3)` returns `Money(100.123)`
- [ ] `Money(100.1234).Round(0)` returns `Money(100)`

### Round with Negative Amounts
- [ ] `Money(-100.125).Round()` returns `Money(-100.12)`
- [ ] `Money(-100.135).Round()` returns `Money(-100.14)`

### Abs (Absolute Value)
- [ ] `Money(-100).Abs()` returns `Money(100)`
- [ ] `Money(100).Abs()` returns `Money(100)`
- [ ] `Money.Zero.Abs()` returns `Money.Zero`

## Implementation

```csharp
public Money Round(int decimals = 2) =>
    new(Math.Round(Amount, decimals, MidpointRounding.ToEven));

public Money Abs() => new(Math.Abs(Amount));
```

## Banker's Rounding Explanation

Banker's rounding (round half to even) is preferred for financial calculations because it minimizes cumulative bias:

| Value | Standard Rounding | Banker's Rounding |
|-------|------------------|-------------------|
| 0.5 | 1 | 0 |
| 1.5 | 2 | 2 |
| 2.5 | 3 | 2 |
| 3.5 | 4 | 4 |

Over many transactions, banker's rounding averages out, while "round half up" creates systematic upward bias.

## Test Data

| Input | Decimals | Expected |
|-------|----------|----------|
| 123.4567 | 2 | 123.46 |
| 123.4550 | 2 | 123.46 (banker's) |
| 123.4650 | 2 | 123.46 (banker's) |
| 123.4750 | 2 | 123.48 (banker's) |
| -50.555 | 2 | -50.56 |

## Business Context

- Interest accruals often produce fractional amounts
- Rounding is typically deferred until capitalization
- Accrual transactions use `MaximumPrecision` flag to skip rounding

---

*Last Updated: 2026-02-03*
