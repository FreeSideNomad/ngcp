# US01: Schedule Type Definition

> **Status**: Not Started
> **Parent Feature**: [F04: Schedule Type](f04-schedule-type.md)
> **Story Points**: 2

## User Story

**As a** product configurator
**I want** to define schedule types with expressions
**So that** recurring transactions are generated automatically

## Description

Implement the ScheduleType record with all properties for defining schedule patterns.

## Acceptance Criteria

### Required Properties
- [ ] Name (string) - unique identifier
- [ ] Label (string) - display name
- [ ] Frequency (ScheduleFrequency) - daily or monthly
- [ ] EndType (ScheduleEndType) - termination mode
- [ ] BusinessDayAdjustment - non-business day handling
- [ ] IntervalExpression (string) - interval between occurrences
- [ ] StartDateExpression (string) - schedule start date

### Optional Properties
- [ ] EndDateExpression - for EndDate termination
- [ ] NumberOfRepeatsExpression - for EndRepeats termination
- [ ] IncludeDatesExpression - additional dates to include
- [ ] ExcludeDatesExpression - dates to exclude
- [ ] Editable - whether schedule can be modified (default true)

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record ScheduleType
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public required ScheduleFrequency Frequency { get; init; }
    public required ScheduleEndType EndType { get; init; }
    public required BusinessDayAdjustment BusinessDayAdjustment { get; init; }
    public required string IntervalExpression { get; init; }
    public required string StartDateExpression { get; init; }
    public string? EndDateExpression { get; init; }
    public string? NumberOfRepeatsExpression { get; init; }
    public string? IncludeDatesExpression { get; init; }
    public string? ExcludeDatesExpression { get; init; }
    public bool Editable { get; init; } = true;
}
```

## YAML Examples

### Daily Accrual Schedule

```yaml
- name: accrual
  label: Daily Accrual
  frequency: daily
  end_type: no_end
  business_day_adjustment: no_adjustment
  interval_expression: "1"
  start_date_expression: "account.start_date"
```

### Monthly Payment Schedule

```yaml
- name: repayment
  label: Monthly Repayment
  frequency: monthly
  end_type: end_date
  business_day_adjustment: next_working_day
  interval_expression: "1"
  start_date_expression: "account.start_date.AddMonths(1)"
  end_date_expression: "account.end_date"
  include_dates_expression: "account.end_date"
```

## Test Cases

```csharp
var schedule = new ScheduleType
{
    Name = "accrual",
    Label = "Daily Accrual",
    Frequency = ScheduleFrequency.Daily,
    EndType = ScheduleEndType.NoEnd,
    BusinessDayAdjustment = BusinessDayAdjustment.NoAdjustment,
    IntervalExpression = "1",
    StartDateExpression = "account.start_date"
};

Assert.Equal("accrual", schedule.Name);
Assert.Equal(ScheduleFrequency.Daily, schedule.Frequency);
Assert.Null(schedule.EndDateExpression);
Assert.True(schedule.Editable);
```

---

*Last Updated: 2026-02-03*
