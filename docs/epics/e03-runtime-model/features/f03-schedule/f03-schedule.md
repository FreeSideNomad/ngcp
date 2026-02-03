# F03: Schedule

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E03: Runtime Model](../../e03-runtime-model.md)

## Overview

Implement the `Schedule` runtime class with calculated dates from schedule type expressions.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Schedule Date Calculation](us01-schedule-date-calculation.md) | IsDue and GetAllDates methods | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Runtime;

public sealed class Schedule
{
    public required DateOnly StartDate { get; init; }
    public required ScheduleEndType EndType { get; init; }
    public required ScheduleFrequency Frequency { get; init; }
    public required int Interval { get; init; }
    public required BusinessDayAdjustment Adjustment { get; init; }
    public DateOnly? EndDate { get; init; }
    public int NumberOfRepeats { get; init; }
    public IReadOnlyList<DateOnly> IncludeDates { get; init; } = [];
    public IReadOnlyList<DateOnly> ExcludeDates { get; init; } = [];

    public bool IsDue(DateOnly testDate);
    public IReadOnlyList<DateOnly> GetAllDates(DateOnly toDate);
}
```

## Acceptance Criteria

- [ ] IsDue returns true on scheduled dates
- [ ] GetAllDates returns all dates up to limit
- [ ] Respects EndType termination rules
- [ ] Includes/excludes override dates work
- [ ] Daily and monthly frequencies calculate correctly

---

*Last Updated: 2026-02-03*
