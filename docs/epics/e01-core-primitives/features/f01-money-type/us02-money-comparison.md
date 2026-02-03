# US02: Money Comparison

> **Status**: Not Started
> **Parent Feature**: [F01: Money Type](f01-money-type.md)
> **Story Points**: 2

## User Story

**As a** domain developer
**I want** to compare Money values
**So that** I can implement business rules based on balance thresholds

## Description

Implement comparison operators and `IComparable<Money>` for Money values to enable sorting, threshold checks, and range validations.

## Acceptance Criteria

### Greater Than (>)
- [ ] `Money(100) > Money(50)` returns `true`
- [ ] `Money(50) > Money(100)` returns `false`
- [ ] `Money(100) > Money(100)` returns `false`

### Less Than (<)
- [ ] `Money(50) < Money(100)` returns `true`
- [ ] `Money(100) < Money(50)` returns `false`
- [ ] `Money(100) < Money(100)` returns `false`

### Greater Than or Equal (>=)
- [ ] `Money(100) >= Money(50)` returns `true`
- [ ] `Money(100) >= Money(100)` returns `true`
- [ ] `Money(50) >= Money(100)` returns `false`

### Less Than or Equal (<=)
- [ ] `Money(50) <= Money(100)` returns `true`
- [ ] `Money(100) <= Money(100)` returns `true`
- [ ] `Money(100) <= Money(50)` returns `false`

### IComparable<Money>.CompareTo
- [ ] `Money(100).CompareTo(Money(50))` returns positive
- [ ] `Money(50).CompareTo(Money(100))` returns negative
- [ ] `Money(100).CompareTo(Money(100))` returns zero

### Sorting
- [ ] List of Money values can be sorted ascending
- [ ] List of Money values can be sorted descending

## Implementation

```csharp
public static bool operator >(Money a, Money b) => a.Amount > b.Amount;
public static bool operator <(Money a, Money b) => a.Amount < b.Amount;
public static bool operator >=(Money a, Money b) => a.Amount >= b.Amount;
public static bool operator <=(Money a, Money b) => a.Amount <= b.Amount;

public int CompareTo(Money other) => Amount.CompareTo(other.Amount);
```

## Test Data

| Comparison | A | B | Expected |
|------------|---|---|----------|
| > | 10000.00 | 9999.99 | true |
| < | -100.00 | 0.00 | true |
| >= | 500.00 | 500.00 | true |
| <= | 0.01 | 0.02 | true |
| CompareTo | 100.00 | 200.00 | -1 |

## Business Context

Comparison operations are critical for:
- Rate tier selection (balance thresholds)
- Minimum balance checks
- Credit limit enforcement
- Fee waiver thresholds

---

*Last Updated: 2026-02-03*
