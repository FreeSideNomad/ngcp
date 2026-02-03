# US01: Schedule Date Calculation

> **Status**: Not Started
> **Parent Feature**: [F03: Schedule](f03-schedule.md)
> **Story Points**: 3

## User Story

**As a** scheduling engine
**I want** to calculate schedule dates
**So that** transactions execute on correct days

## Acceptance Criteria

### IsDue Method
- [ ] Returns true when testDate is a scheduled date
- [ ] Respects EndDate/EndRepeats termination
- [ ] Handles IncludeDates additions
- [ ] Handles ExcludeDates removals

### GetAllDates Method
- [ ] Returns all dates from StartDate to toDate
- [ ] Daily frequency with interval 1 = every day
- [ ] Monthly frequency with interval 1 = same day each month
- [ ] Sorted in ascending order

### Frequency Calculation
- [ ] Daily: StartDate.AddDays(interval * n)
- [ ] Monthly: StartDate.AddMonths(interval * n)

## Test Cases

```csharp
// Daily schedule
var daily = new Schedule
{
    StartDate = new DateOnly(2024, 1, 1),
    Frequency = ScheduleFrequency.Daily,
    Interval = 1,
    EndType = ScheduleEndType.NoEnd,
    Adjustment = BusinessDayAdjustment.NoAdjustment
};

Assert.True(daily.IsDue(new DateOnly(2024, 1, 1)));
Assert.True(daily.IsDue(new DateOnly(2024, 6, 15)));

// Monthly schedule
var monthly = new Schedule
{
    StartDate = new DateOnly(2024, 1, 15),
    Frequency = ScheduleFrequency.Monthly,
    Interval = 1,
    EndType = ScheduleEndType.EndDate,
    EndDate = new DateOnly(2024, 12, 15),
    Adjustment = BusinessDayAdjustment.NoAdjustment
};

var dates = monthly.GetAllDates(new DateOnly(2024, 12, 31));
Assert.Equal(12, dates.Count); // Jan-Dec 15th
Assert.False(monthly.IsDue(new DateOnly(2024, 1, 16)));
```

---

*Last Updated: 2026-02-03*
