# E02: Configuration Model

> **Status**: Not Started
> **Priority**: P0
> **Dependencies**: [E01: Core Primitives](../e01-core-primitives/e01-core-primitives.md)
> **Epic Owner**: TBD

## Overview

Implement the knowledge-level configuration types that define product behavior. These types are deserialized from YAML/JSON and remain immutable during account processing. They form the "blueprint" from which account instances are created.

## Goals

1. Define all configuration types matching Python reference implementation
2. Enable product definition through YAML configuration
3. Support expression-based business rules
4. Provide type-safe access to configuration elements

## Features

| Feature | Description | Priority | Status |
|---------|-------------|----------|--------|
| [F01: Position Type](features/f01-position-type/f01-position-type.md) | Balance bucket definition | P0 | Not Started |
| [F02: Transaction Type](features/f02-transaction-type/f02-transaction-type.md) | Transaction with position rules | P0 | Not Started |
| [F03: Rate Type](features/f03-rate-type/f03-rate-type.md) | Date-effective tiered rates | P0 | Not Started |
| [F04: Schedule Type](features/f04-schedule-type/f04-schedule-type.md) | Recurring schedule definition | P0 | Not Started |
| [F05: Scheduled Transaction](features/f05-scheduled-transaction/f05-scheduled-transaction.md) | Schedule-driven transaction | P0 | Not Started |
| [F06: Triggered Transaction](features/f06-triggered-transaction/f06-triggered-transaction.md) | Cascade transaction on trigger | P0 | Not Started |
| [F07: Property Type](features/f07-property-type/f07-property-type.md) | Configurable account properties | P0 | Not Started |
| [F08: Date Type](features/f08-date-type/f08-date-type.md) | Named date fields | P0 | Not Started |
| [F09: Instalment Type](features/f09-instalment-type/f09-instalment-type.md) | Loan instalment configuration | P1 | Not Started |
| [F10: Account Type](features/f10-account-type/f10-account-type.md) | Master product definition | P0 | Not Started |

## Technical Context

### Namespace

```
AccountServicing.Domain.Configuration
```

### Design Principles

1. **Immutability**: All configuration types are records with init-only properties
2. **Required Properties**: Use `required` modifier for mandatory fields
3. **Optional Collections**: Default empty collections, not null
4. **String Expressions**: Business logic as string expressions evaluated at runtime
5. **Name-based References**: Types reference each other by name (string), not object reference

### Knowledge Level Pattern

```
┌─────────────────────────────────────────────────┐
│                 KNOWLEDGE LEVEL                  │
│  (Configuration - defines behavior)              │
├─────────────────────────────────────────────────┤
│  AccountType                                     │
│    ├── PositionType[]                           │
│    ├── TransactionType[]                        │
│    │     └── PositionRule[]                     │
│    ├── RateType{}                               │
│    │     └── RateTier[]                         │
│    ├── ScheduleType[]                           │
│    ├── ScheduledTransaction[]                   │
│    ├── TriggeredTransaction[]                   │
│    ├── PropertyType[]                           │
│    ├── DateTypeDefinition[]                     │
│    └── InstalmentType?                          │
└─────────────────────────────────────────────────┘
                      │
                      │ instantiates
                      ▼
┌─────────────────────────────────────────────────┐
│               OPERATIONAL LEVEL                  │
│  (Runtime - holds state)                         │
├─────────────────────────────────────────────────┤
│  Account                                         │
│    ├── Position{}                               │
│    ├── Transaction[]                            │
│    ├── Schedule{}                               │
│    ├── PropertyValue{}                          │
│    ├── Dates{}                                  │
│    └── Instalment{}                             │
└─────────────────────────────────────────────────┘
```

## Acceptance Criteria

- [ ] All configuration types match Python reference implementation
- [ ] Types are immutable (records with init-only setters)
- [ ] AccountType provides lookup methods for child types
- [ ] YAML from reference implementation can be deserialized
- [ ] Unit tests cover all public methods
- [ ] Architecture tests verify Configuration depends only on Primitives

## Reference Implementation Mapping

| Python | C# |
|--------|-----|
| `PositionType` | `PositionType` |
| `PositionRule` | `PositionRule` |
| `TransactionType` | `TransactionType` |
| `RateType` | `RateType` |
| `ScheduleType` | `ScheduleType` |
| `ScheduledTransaction` | `ScheduledTransaction` |
| `TriggeredTransaction` | `TriggeredTransaction` |
| `PropertyType` | `PropertyType` |
| `DateTypeDefinition` | `DateTypeDefinition` |
| `InstalmentType` | `InstalmentType` |
| `AccountType` | `AccountType` |

---

*Last Updated: 2026-02-03*
