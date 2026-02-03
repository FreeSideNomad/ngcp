# F04: Schedule Enums

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E01: Core Primitives](../../e01-core-primitives.md)

## Overview

Implement enumerations for schedule-related concepts: frequency, end type, business day adjustment, and timing. These enums control how recurring transactions are scheduled and when they execute.

## Goals

1. Define schedule frequency options (daily, monthly)
2. Define schedule termination modes
3. Define business day adjustment rules
4. Define transaction timing within a day

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Schedule Frequency](us01-schedule-frequency.md) | Daily and monthly frequency enum | P0 | Not Started |
| [US02: Schedule End Type](us02-schedule-end-type.md) | Schedule termination modes | P0 | Not Started |
| [US03: Business Day Adjustment](us03-business-day-adjustment.md) | Non-business day handling | P0 | Not Started |
| [US04: Transaction Timing](us04-transaction-timing.md) | Start of day vs end of day | P0 | Not Started |

## Technical Design

### Enumerations

```csharp
namespace AccountServicing.Domain.Primitives;

public enum ScheduleFrequency
{
    Daily,
    Monthly
}

public enum ScheduleEndType
{
    NoEnd,
    EndDate,
    EndRepeats
}

public enum BusinessDayAdjustment
{
    NoAdjustment,
    NextWorkingDay,
    PreviousWorkingDay,
    ClosestWorkingDay
}

public enum ScheduledTransactionTiming
{
    StartOfDay,
    EndOfDay
}
```

## Business Context

### Schedule Examples

| Product | Frequency | End Type | Timing |
|---------|-----------|----------|--------|
| Daily interest accrual | Daily | NoEnd | EndOfDay |
| Monthly fee | Monthly | NoEnd | EndOfDay |
| Loan repayment | Monthly | EndDate | StartOfDay |
| Fixed term deposit | Monthly | EndRepeats | EndOfDay |

### Business Day Scenarios

| Original Date | Adjustment | Result (if weekend) |
|---------------|------------|---------------------|
| Saturday | NextWorkingDay | Monday |
| Sunday | PreviousWorkingDay | Friday |
| Sunday | ClosestWorkingDay | Monday |
| Month-end Sunday | ClosestWorkingDay | Friday or Monday |

## Acceptance Criteria

- [ ] All enum values are defined
- [ ] Each enum has XML documentation
- [ ] Enums can be serialized to/from YAML
- [ ] Default values are appropriate (first enum value)

---

*Last Updated: 2026-02-03*
