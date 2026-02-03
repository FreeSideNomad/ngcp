# F10: Account Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `AccountType` configuration class that serves as the master product definition containing all configuration for an account type. This is the root of the knowledge-level model.

## Goals

1. Aggregate all configuration types into single product definition
2. Provide lookup methods for child types
3. Enable YAML serialization/deserialization
4. Support multiple account types per system

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Account Type Definition](us01-account-type-definition.md) | Define account type class | P0 | Not Started |
| [US02: Type Lookup Methods](us02-type-lookup-methods.md) | Implement lookup methods | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed class AccountType
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public IReadOnlyList<PositionType> PositionTypes { get; init; } = [];
    public IReadOnlyList<TransactionType> TransactionTypes { get; init; } = [];
    public IReadOnlyList<DateTypeDefinition> DateTypes { get; init; } = [];
    public IReadOnlyDictionary<string, RateType> RateTypes { get; init; } = new Dictionary<string, RateType>();
    public IReadOnlyList<ScheduleType> ScheduleTypes { get; init; } = [];
    public IReadOnlyList<ScheduledTransaction> ScheduledTransactions { get; init; } = [];
    public IReadOnlyList<TriggeredTransaction> TriggeredTransactions { get; init; } = [];
    public IReadOnlyList<PropertyType> PropertyTypes { get; init; } = [];
    public InstalmentType? InstalmentType { get; init; }

    public TransactionType GetTransactionType(string name);
    public RateType GetRateType(string name);
    public TriggeredTransaction? GetTriggeredTransaction(string triggerTypeName);
    public ScheduleType GetScheduleType(string name);
}
```

## Business Context

### Product Examples

| Name | Label | Key Features |
|------|-------|--------------|
| savingsAccount | Savings Account | Interest accrual, monthly capitalization |
| loan | Term Loan | Principal, interest, instalments |
| checkingAccount | Checking Account | Fees, overdraft |

## Acceptance Criteria

- [ ] AccountType aggregates all configuration types
- [ ] Collections default to empty, not null
- [ ] RateTypes stored as dictionary for O(1) lookup
- [ ] InstalmentType is optional (nullable)
- [ ] Lookup methods throw on missing items
- [ ] Can be deserialized from YAML

---

*Last Updated: 2026-02-03*
