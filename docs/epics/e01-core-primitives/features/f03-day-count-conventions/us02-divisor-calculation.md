# US02: Divisor Calculation

> **Status**: Not Started
> **Parent Feature**: [F03: Day Count Conventions](f03-day-count-conventions.md)
> **Story Points**: 1

## User Story

**As a** interest calculation engine
**I want** to get the year divisor for a day count convention
**So that** I can calculate daily interest correctly

## Description

Implement an extension method that returns the appropriate divisor (days in year) for each day count convention, considering leap years for ActualActual.

## Acceptance Criteria

### Fixed Divisors
- [ ] `Actual365.GetDivisor(anyDate)` returns `365`
- [ ] `Actual360.GetDivisor(anyDate)` returns `360`
- [ ] `Thirty360.GetDivisor(anyDate)` returns `360`

### Leap Year Handling
- [ ] `ActualActual.GetDivisor(2024-06-15)` returns `366` (leap year)
- [ ] `ActualActual.GetDivisor(2025-06-15)` returns `365` (non-leap year)
- [ ] `ActualActual.GetDivisor(2000-01-01)` returns `366` (century leap year)
- [ ] `ActualActual.GetDivisor(1900-01-01)` returns `365` (century non-leap)

### Error Handling
- [ ] Invalid enum value throws `ArgumentOutOfRangeException`

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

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

## Test Data

| Convention | Date | Expected Divisor |
|------------|------|------------------|
| Actual365 | 2024-02-29 | 365 |
| Actual365 | 2025-06-15 | 365 |
| Actual360 | 2024-02-29 | 360 |
| Thirty360 | 2025-01-31 | 360 |
| ActualActual | 2024-01-01 | 366 |
| ActualActual | 2024-12-31 | 366 |
| ActualActual | 2025-01-01 | 365 |
| ActualActual | 2100-01-01 | 365 |

## Usage Example

```csharp
var principal = 10000m;
var rate = 0.05m;
var convention = DayCountConvention.Actual365;
var date = new DateOnly(2024, 6, 15);

var dailyInterest = principal * rate / convention.GetDivisor(date);
// = 10000 * 0.05 / 365 = 1.369863...
```

---

*Last Updated: 2026-02-03*
