# F03: Day Count Conventions

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E01: Core Primitives](../../e01-core-primitives.md)

## Overview

Implement the `DayCountConvention` enumeration and extension methods for calculating interest accrual divisors. Day count conventions determine how interest is calculated based on the number of days in a period relative to the assumed days in a year.

## Goals

1. Define standard day count conventions used in financial products
2. Calculate correct divisors for interest calculations
3. Support leap year handling for ActualActual convention

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Day Count Enum](us01-day-count-enum.md) | Define day count convention enumeration | P0 | Not Started |
| [US02: Divisor Calculation](us02-divisor-calculation.md) | Calculate year divisor for each convention | P0 | Not Started |

## Technical Design

### Type Definition

```csharp
namespace AccountServicing.Domain.Primitives;

public enum DayCountConvention
{
    Actual365,      // Actual days / 365
    Actual360,      // Actual days / 360
    Thirty360,      // 30 days per month / 360
    ActualActual    // Actual days / actual days in year (365 or 366)
}
```

### Extension Method

```csharp
public static class DayCountConventionExtensions
{
    public static int GetDivisor(this DayCountConvention convention, DateOnly date) =>
        convention switch
        {
            DayCountConvention.Actual365 => 365,
            DayCountConvention.Actual360 => 360,
            DayCountConvention.Thirty360 => 360,
            DayCountConvention.ActualActual => DateTime.IsLeapYear(date.Year) ? 366 : 365,
            _ => throw new ArgumentOutOfRangeException(nameof(convention))
        };
}
```

## Business Context

### Common Usage by Product Type

| Product | Typical Convention | Reason |
|---------|-------------------|--------|
| Savings | Actual/365 | Standard in many jurisdictions |
| Money Market | Actual/360 | US money market convention |
| Mortgages | Thirty/360 | Simplifies monthly calculations |
| Bonds | ActualActual | ISDA standard for many bonds |

### Interest Formula

```
Daily Interest = Principal × Rate × (1 / Divisor)
```

## Acceptance Criteria

- [ ] All four day count conventions are defined
- [ ] GetDivisor returns correct value for each convention
- [ ] ActualActual correctly handles leap years
- [ ] Extension method works with switch expression

---

*Last Updated: 2026-02-03*
