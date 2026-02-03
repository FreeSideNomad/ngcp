# E03: Runtime Model

> **Status**: Not Started
> **Priority**: P0
> **Dependencies**: [E01: Core Primitives](../e01-core-primitives/e01-core-primitives.md), [E02: Configuration Model](../e02-configuration-model/e02-configuration-model.md)
> **Epic Owner**: TBD

## Overview

Implement the operational-level runtime types that represent account instances and their state during processing. These types are instantiated from configuration types and hold mutable state.

## Goals

1. Implement runtime account with positions and schedules
2. Support transaction posting with position updates
3. Enable property storage (simple and value-dated)
4. Manage instalment state for loan products

## Features

| Feature | Description | Priority | Status |
|---------|-------------|----------|--------|
| [F01: Position](features/f01-position/f01-position.md) | Runtime balance bucket | P0 | Not Started |
| [F02: Transaction](features/f02-transaction/f02-transaction.md) | Posted transaction record | P0 | Not Started |
| [F03: Schedule](features/f03-schedule/f03-schedule.md) | Runtime schedule instance | P0 | Not Started |
| [F04: Property Value](features/f04-property-value/f04-property-value.md) | Value-dated property storage | P0 | Not Started |
| [F05: Account](features/f05-account/f05-account.md) | Runtime account instance | P0 | Not Started |

## Technical Context

### Namespace

```
AccountServicing.Domain.Runtime
```

### Knowledge vs Operational Level

```
Configuration (Knowledge)         Runtime (Operational)
─────────────────────────────    ─────────────────────────
PositionType                  →  Position
TransactionType               →  Transaction
ScheduleType                  →  Schedule
PropertyType                  →  PropertyValue<T>
AccountType                   →  Account
InstalmentType                →  Instalment
```

### Mutability

Runtime types are mutable (unlike configuration types):
- Position.Amount changes with transactions
- Account.Transactions grows over time
- Schedule caches computed dates

## Acceptance Criteria

- [ ] Position applies Credit/Debit/Set operations correctly
- [ ] Transaction is immutable once created
- [ ] Schedule calculates due dates correctly
- [ ] PropertyValue supports date-based lookups
- [ ] Account initializes from AccountType
- [ ] Account can add transactions and update positions

---

*Last Updated: 2026-02-03*
