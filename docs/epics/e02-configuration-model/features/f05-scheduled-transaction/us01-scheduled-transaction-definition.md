# US01: Scheduled Transaction Definition

> **Status**: Not Started
> **Parent Feature**: [F05: Scheduled Transaction](f05-scheduled-transaction.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to bind schedules to transaction types
**So that** transactions are generated automatically on schedule

## Description

Implement the ScheduledTransaction record that defines which transaction type is generated when a schedule is due.

## Acceptance Criteria

### Required Properties
- [ ] ScheduleName (string) - references a ScheduleType
- [ ] Timing (ScheduledTransactionTiming) - StartOfDay or EndOfDay
- [ ] GeneratedTransactionType (string) - references a TransactionType
- [ ] AmountExpression (string) - expression for transaction amount

### Expression Context
- [ ] Expression has access to `account` object
- [ ] Expression has access to `accountType` object
- [ ] Expression has access to `value_date`

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record ScheduledTransaction
{
    /// <summary>Name of the schedule that triggers this transaction.</summary>
    public required string ScheduleName { get; init; }

    /// <summary>When during the day this executes (StartOfDay, EndOfDay).</summary>
    public required ScheduledTransactionTiming Timing { get; init; }

    /// <summary>Name of the transaction type to generate.</summary>
    public required string GeneratedTransactionType { get; init; }

    /// <summary>Expression evaluating to the transaction amount.</summary>
    public required string AmountExpression { get; init; }
}
```

## YAML Examples

### Interest Accrual

```yaml
- schedule_name: accrual
  timing: end_of_day
  generated_transaction_type: interestAccrued
  amount_expression: "account.current * accountType.interest.GetRate(value_date, account.current) / 365"
```

### Interest Capitalization

```yaml
- schedule_name: compounding
  timing: end_of_day
  generated_transaction_type: capitalized
  amount_expression: "account.accrued"
```

### Monthly Fee

```yaml
- schedule_name: compounding
  timing: end_of_day
  generated_transaction_type: fee
  amount_expression: "account.monthlyFee[value_date]"
```

## Test Cases

```csharp
var scheduled = new ScheduledTransaction
{
    ScheduleName = "accrual",
    Timing = ScheduledTransactionTiming.EndOfDay,
    GeneratedTransactionType = "interestAccrued",
    AmountExpression = "account.current * 0.05 / 365"
};

Assert.Equal("accrual", scheduled.ScheduleName);
Assert.Equal(ScheduledTransactionTiming.EndOfDay, scheduled.Timing);
Assert.Equal("interestAccrued", scheduled.GeneratedTransactionType);
```

---

*Last Updated: 2026-02-03*
