# F09: Instalment Type

> **Status**: Not Started
> **Priority**: P1
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `InstalmentType` configuration record that defines instalment/amortization configuration for loan products. Supports solving for payment amounts that achieve zero balance at maturity.

## Goals

1. Configure instalment schedules for loans
2. Define solver target (position and date)
3. Link to payment transaction type

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Instalment Type Definition](us01-instalment-type-definition.md) | Define instalment type record | P1 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record InstalmentType
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public required ScheduledTransactionTiming Timing { get; init; }
    public required string ScheduleName { get; init; }
    public required string TransactionType { get; init; }
    public required string PropertyName { get; init; }
    public required string SolveForZeroPosition { get; init; }
    public required string SolveForDate { get; init; }
}
```

## Business Context

### Loan Instalment Solving

The solver finds the payment amount where:
- After all scheduled payments through maturity
- The target position (principal) equals zero
- On the target date (maturity date)

### Example Configuration

For a 5-year loan:
- Schedule: Monthly payments
- Transaction: redemption
- Property: payment (stores solved amount)
- Solve for: principal = 0 at end_date

## Acceptance Criteria

- [ ] InstalmentType links schedule, transaction, property
- [ ] Solver targets a position and date
- [ ] Used by amortization solver to find payment amount

---

*Last Updated: 2026-02-03*
