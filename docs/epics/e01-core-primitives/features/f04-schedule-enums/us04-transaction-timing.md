# US04: Transaction Timing

> **Status**: Not Started
> **Parent Feature**: [F04: Schedule Enums](f04-schedule-enums.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to specify when during the day a transaction executes
**So that** transactions occur in the correct sequence

## Description

Define the `ScheduledTransactionTiming` enumeration to control whether transactions execute at the start or end of the processing day.

## Acceptance Criteria

### Enum Values
- [ ] `StartOfDay` - Transaction executes before other daily processing
- [ ] `EndOfDay` - Transaction executes after other daily processing

### Documentation
- [ ] Each value has XML documentation

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

/// <summary>
/// When during the day a scheduled transaction executes.
/// </summary>
public enum ScheduledTransactionTiming
{
    /// <summary>Execute at the start of the day, before other processing.</summary>
    StartOfDay,

    /// <summary>Execute at the end of the day, after other processing.</summary>
    EndOfDay
}
```

## Processing Order

On any given value date, transactions are processed in this order:

1. **StartOfDay scheduled transactions**
   - Loan advances (funds available for use)
   - Instalment payments (reduce balance before accrual)

2. **External transactions**
   - Deposits
   - Withdrawals
   - Manual postings

3. **EndOfDay scheduled transactions**
   - Interest accrual (based on end-of-day balance)
   - Fee charges
   - Interest capitalization

## Usage Context

| Transaction | Timing | Rationale |
|-------------|--------|-----------|
| Loan advance | StartOfDay | Principal available before accrual |
| Payment | StartOfDay | Reduces principal before accrual |
| Interest accrual | EndOfDay | Based on day-end balance |
| Monthly fee | EndOfDay | Charged after all other activity |
| Interest capitalization | EndOfDay | After accrual completes |

## Business Impact

The timing affects interest calculations:

```
Scenario: $100 deposit on Day 1

With deposit as "StartOfDay":
- Interest accrues on $100 for Day 1

With deposit as external transaction:
- Interest accrues on $100 for Day 1 (processed before EndOfDay)

With deposit as "EndOfDay":
- No interest for Day 1 (deposit after accrual)
```

---

*Last Updated: 2026-02-03*
