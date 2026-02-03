# F01: Calendar

> **Status**: Not Started
> **Priority**: P1
> **Parent Epic**: [E06: Calendar System](../../e06-calendar-system.md)

## Overview

Implement the `Calendar` class with holiday management and business day calculation methods.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Business Day Checks](us01-business-day-checks.md) | IsBusinessDay and adjustments | P1 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Calendar;

public sealed class Calendar
{
    public required string Name { get; init; }
    public bool IsDefault { get; init; }
    private readonly List<HolidayDate> _holidays = new();

    public Calendar Add(string description, DateOnly value);
    public bool IsBusinessDay(DateOnly date);
    public DateOnly GetNextBusinessDay(DateOnly date);
    public DateOnly GetPreviousBusinessDay(DateOnly date);
    public DateOnly GetCalculatedBusinessDay(DateOnly date, BusinessDayCalculation adjustment);
}

public sealed record HolidayDate
{
    public required string Description { get; init; }
    public required DateOnly Value { get; init; }
}
```

## Acceptance Criteria

- [ ] Weekends identified as non-business days
- [ ] Added holidays identified as non-business days
- [ ] Adjustment methods find nearest business day
- [ ] Different adjustment rules work correctly

---

*Last Updated: 2026-02-03*
