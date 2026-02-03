# F01: Day Processing

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E05: Account Valuation](../../e05-account-valuation.md)

## Overview

Implement StartOfDay and EndOfDay processing methods that execute scheduled transactions for a given date.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Start and End of Day](us01-start-and-end-of-day.md) | Process scheduled transactions by timing | P0 | Not Started |

## Technical Design

```csharp
public void StartOfDay(DateOnly valueDate)
{
    foreach (var scheduled in _accountType.ScheduledTransactions)
    {
        if (scheduled.Timing == ScheduledTransactionTiming.StartOfDay)
            CreateTransactionIfDue(valueDate, scheduled);
    }
    ProcessInstalments(valueDate, ScheduledTransactionTiming.StartOfDay);
}

public void EndOfDay(DateOnly valueDate)
{
    foreach (var scheduled in _accountType.ScheduledTransactions)
    {
        if (scheduled.Timing == ScheduledTransactionTiming.EndOfDay)
            CreateTransactionIfDue(valueDate, scheduled);
    }
    ProcessInstalments(valueDate, ScheduledTransactionTiming.EndOfDay);
}
```

## Acceptance Criteria

- [ ] StartOfDay processes StartOfDay scheduled transactions
- [ ] EndOfDay processes EndOfDay scheduled transactions
- [ ] Instalments process at correct timing
- [ ] Schedule IsDue check filters correctly

---

*Last Updated: 2026-02-03*
