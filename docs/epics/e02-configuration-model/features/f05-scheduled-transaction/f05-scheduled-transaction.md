# F05: Scheduled Transaction

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `ScheduledTransaction` configuration record that binds a schedule to a transaction type with an amount expression. When the schedule is due, this transaction is automatically generated.

## Goals

1. Link schedules to transaction types
2. Specify transaction timing within the day
3. Define amount calculation expressions

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Scheduled Transaction Definition](us01-scheduled-transaction-definition.md) | Define scheduled transaction record | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record ScheduledTransaction
{
    public required string ScheduleName { get; init; }
    public required ScheduledTransactionTiming Timing { get; init; }
    public required string GeneratedTransactionType { get; init; }
    public required string AmountExpression { get; init; }
}
```

## Business Context

### Scheduled Transaction Examples

| Schedule | Timing | Transaction | Amount Expression |
|----------|--------|-------------|-------------------|
| accrual | EndOfDay | interestAccrued | account.current * rate / 365 |
| compounding | EndOfDay | capitalized | account.accrued |
| fee_schedule | EndOfDay | fee | account.monthlyFee |

## Acceptance Criteria

- [ ] ScheduledTransaction links schedule to transaction type
- [ ] Timing specifies StartOfDay or EndOfDay
- [ ] AmountExpression is evaluated at runtime
- [ ] Multiple scheduled transactions can use same schedule

---

*Last Updated: 2026-02-03*
