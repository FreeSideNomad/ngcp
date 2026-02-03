# E01: Core Primitives

> **Status**: Not Started
> **Priority**: P0
> **Dependencies**: None
> **Epic Owner**: TBD

## Overview

Implement the foundational value types and enumerations that form the building blocks for all other components. These primitives provide type safety, domain-specific operations, and consistent behavior across the Account Servicing bounded context.

## Goals

1. Type-safe monetary calculations without floating-point errors
2. Consistent rate tier lookups for tiered interest/fee calculations
3. Clear enumeration of business concepts (frequencies, adjustments, operations)
4. Immutable value objects following DDD best practices

## Features

| Feature | Description | Priority | Status |
|---------|-------------|----------|--------|
| [F01: Money Type](features/f01-money-type/f01-money-type.md) | Monetary amount value object | P0 | Not Started |
| [F02: Rate Tier](features/f02-rate-tier/f02-rate-tier.md) | Tiered rate structure for interest/fees | P0 | Not Started |
| [F03: Day Count Conventions](features/f03-day-count-conventions/f03-day-count-conventions.md) | Interest calculation day count methods | P0 | Not Started |
| [F04: Schedule Enums](features/f04-schedule-enums/f04-schedule-enums.md) | Schedule-related enumerations | P0 | Not Started |
| [F05: Transaction Enums](features/f05-transaction-enums/f05-transaction-enums.md) | Transaction operation enumerations | P0 | Not Started |

## Technical Context

### Namespace

```
AccountServicing.Domain.Primitives
```

### Key Design Decisions

1. **Money as record struct**: Use `readonly record struct` for value semantics and memory efficiency
2. **Currency at Account level**: Money type does not carry currency; currency is determined by containing Account
3. **Decimal precision**: Use `decimal` (not `double`) for financial calculations
4. **Banker's rounding**: Use `MidpointRounding.ToEven` for financial rounding

### Reference Implementation

Python equivalents from `transaction-accounts`:
- `Decimal` type for amounts
- `RateTier` dataclass
- Enum classes for schedules and operations

## Acceptance Criteria

- [ ] All value types are immutable
- [ ] Money arithmetic produces correct results for edge cases
- [ ] Rate tier lookups correctly identify applicable tier
- [ ] Day count conventions calculate correct divisors
- [ ] All enums have XML documentation
- [ ] Unit tests cover all public methods
- [ ] Architecture tests verify Primitives has no dependencies

## Out of Scope

- Currency conversion (future consideration)
- Exchange rate handling
- Date/time zones (handled at application layer)

---

*Last Updated: 2026-02-03*
