# US01: Day Count Enum

> **Status**: Not Started
> **Parent Feature**: [F03: Day Count Conventions](f03-day-count-conventions.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to specify the day count convention for interest calculations
**So that** interest accrues according to the correct financial standard

## Description

Define an enumeration of standard day count conventions used in financial calculations.

## Acceptance Criteria

### Enum Values
- [ ] `Actual365` - Actual days divided by 365
- [ ] `Actual360` - Actual days divided by 360
- [ ] `Thirty360` - 30 days per month divided by 360
- [ ] `ActualActual` - Actual days divided by actual days in year

### Documentation
- [ ] Each enum value has XML documentation explaining its use
- [ ] Examples of products using each convention are documented

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

/// <summary>
/// Day count conventions for interest calculations.
/// </summary>
public enum DayCountConvention
{
    /// <summary>Actual days / 365</summary>
    Actual365,

    /// <summary>Actual days / 360</summary>
    Actual360,

    /// <summary>30 days per month / 360</summary>
    Thirty360,

    /// <summary>Actual days / actual days in year (365 or 366)</summary>
    ActualActual
}
```

## Convention Details

### Actual/365 (Fixed)
- Numerator: Actual calendar days
- Denominator: Always 365 (even in leap years)
- Used: UK gilts, many savings accounts

### Actual/360
- Numerator: Actual calendar days
- Denominator: Always 360
- Used: US money market, LIBOR-based products
- Note: Results in slightly higher effective rate

### 30/360
- Numerator: Assumes 30 days per month
- Denominator: Always 360
- Used: US corporate bonds, mortgages
- Simplifies calculations to monthly basis

### Actual/Actual (ISDA)
- Numerator: Actual calendar days
- Denominator: 365 or 366 depending on year
- Used: Government bonds, swap markets
- Most accurate but complex

---

*Last Updated: 2026-02-03*
