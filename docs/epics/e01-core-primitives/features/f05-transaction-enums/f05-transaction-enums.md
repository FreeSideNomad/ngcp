# F05: Transaction Enums

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E01: Core Primitives](../../e01-core-primitives.md)

## Overview

Implement enumerations for transaction-related concepts: operations that can be applied to positions, and data types for configurable properties.

## Goals

1. Define position modification operations (credit, debit, set)
2. Define property data types for account configuration

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Transaction Operation](us01-transaction-operation.md) | Position modification operations | P0 | Not Started |
| [US02: Data Type](us02-data-type.md) | Property data types | P0 | Not Started |

## Technical Design

### Enumerations

```csharp
namespace AccountServicing.Domain.Primitives;

public enum TransactionOperation
{
    Credit,
    Debit,
    Set
}

public enum DataType
{
    Decimal,
    String,
    Boolean
}
```

## Business Context

### Transaction Operations

| Operation | Effect | Example |
|-----------|--------|---------|
| Credit | Increase position | Deposit → Credit current |
| Debit | Decrease position | Withdrawal → Debit current |
| Set | Replace position | Adjustment → Set balance |

### Data Types for Properties

| Type | Use Case | Example |
|------|----------|---------|
| Decimal | Numeric values | Monthly fee amount |
| String | Text values | Account name |
| Boolean | Flags | Overdraft allowed |

## Acceptance Criteria

- [ ] All enum values are defined
- [ ] Each enum has XML documentation
- [ ] TransactionOperation supports all ledger operations
- [ ] DataType covers common property types

---

*Last Updated: 2026-02-03*
