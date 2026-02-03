# F02: Transaction Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `TransactionType` and `PositionRule` configuration types. Transaction types define operations that can be posted to accounts and specify which positions they affect through position rules.

## Goals

1. Define transaction operations with position effects
2. Support multiple position rules per transaction
3. Enable maximum precision mode for accruals

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Position Rule](us01-position-rule.md) | Define position modification rule | P0 | Not Started |
| [US02: Transaction Type Definition](us02-transaction-type-definition.md) | Define transaction type record | P0 | Not Started |

## Technical Design

### Type Definitions

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record PositionRule
{
    public required TransactionOperation Operation { get; init; }
    public required string PositionTypeName { get; init; }
}

public sealed record TransactionType
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public IReadOnlyList<PositionRule> PositionRules { get; init; } = [];
    public bool MaximumPrecision { get; init; } = false;
}
```

## Business Context

### Transaction Type Examples

| Name | Operation | Positions Affected |
|------|-----------|-------------------|
| deposit | Credit | current |
| withdrawal | Debit | current |
| interestAccrued | Credit | accrued |
| interestCapitalized | Credit current, Debit accrued | current, accrued |
| fee | Debit | current |

### Maximum Precision

When `MaximumPrecision = true`:
- Transaction amounts are not rounded
- Used for accrual transactions where small amounts accumulate
- Rounding happens at capitalization, not accrual

## Acceptance Criteria

- [ ] PositionRule specifies operation and position type name
- [ ] TransactionType has name, label, and position rules
- [ ] MaximumPrecision defaults to false
- [ ] PositionRules defaults to empty list
- [ ] Transaction with multiple rules affects multiple positions

---

*Last Updated: 2026-02-03*
