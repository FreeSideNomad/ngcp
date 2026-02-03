# F06: Triggered Transaction

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `TriggeredTransaction` configuration record that defines cascade transactions fired when a trigger transaction is posted. Common use case: withholding tax triggered by interest capitalization.

## Goals

1. Define cascade transaction relationships
2. Access trigger transaction in amount expressions
3. Support automatic tax calculations

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Triggered Transaction Definition](us01-triggered-transaction-definition.md) | Define triggered transaction record | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record TriggeredTransaction
{
    public required string TriggerTransactionTypeName { get; init; }
    public required string GeneratedTransactionType { get; init; }
    public required string AmountExpression { get; init; }
}
```

## Business Context

### Triggered Transaction Examples

| Trigger | Generated | Amount Expression |
|---------|-----------|-------------------|
| capitalized | withholdingTax | transaction.Amount * account.withholdingTax |
| fee | feeVAT | transaction.Amount * 0.15 |

### Withholding Tax Example

When interest is capitalized:
1. Interest moves from accrued to current balance
2. Withholding tax is calculated on the capitalized amount
3. Tax is posted to withholding position

## Acceptance Criteria

- [ ] TriggeredTransaction defines trigger and generated types
- [ ] AmountExpression has access to trigger `transaction`
- [ ] Multiple triggers can exist for different transaction types
- [ ] Triggered transactions execute immediately after trigger

---

*Last Updated: 2026-02-03*
