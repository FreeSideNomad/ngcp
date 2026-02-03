# F04: Schedule Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `ScheduleType` configuration record that defines recurring schedule patterns for automated transactions. Schedule types specify frequency, termination rules, and business day adjustments.

## Goals

1. Define schedule patterns with expressions
2. Support daily and monthly frequencies
3. Configure schedule termination modes
4. Handle business day adjustments

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Schedule Type Definition](us01-schedule-type-definition.md) | Define schedule type record | P0 | Not Started |

## Technical Design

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

## Business Context

### Schedule Examples

| Schedule | Frequency | EndType | Expression |
|----------|-----------|---------|------------|
| Daily accrual | Daily | NoEnd | interval=1, start=account.start_date |
| Monthly fee | Monthly | NoEnd | interval=1, start=account.start_date.AddMonths(1) |
| Loan payments | Monthly | EndDate | end=account.maturity_date |

## Acceptance Criteria

- [ ] All schedule properties can be configured
- [ ] Expressions are stored as strings for runtime evaluation
- [ ] Optional expressions can be null
- [ ] Editable defaults to true

---

*Last Updated: 2026-02-03*
