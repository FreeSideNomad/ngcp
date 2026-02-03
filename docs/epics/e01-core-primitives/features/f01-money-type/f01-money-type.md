# F01: Money Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E01: Core Primitives](../../e01-core-primitives.md)

## Overview

Implement a `Money` value type representing monetary amounts. The type provides type-safe arithmetic operations, comparison, and rounding while avoiding floating-point precision issues inherent in financial calculations.

## Goals

1. Prevent accidental mixing of monetary and non-monetary values
2. Provide intuitive arithmetic operations
3. Support financial rounding conventions
4. Enable value-based equality comparisons

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Money Arithmetic](us01-money-arithmetic.md) | Addition, subtraction, multiplication, division | P0 | Not Started |
| [US02: Money Comparison](us02-money-comparison.md) | Equality and ordering operations | P0 | Not Started |
| [US03: Money Rounding](us03-money-rounding.md) | Financial rounding with banker's rounding | P0 | Not Started |
| [US04: Money Conversions](us04-money-conversions.md) | Implicit/explicit conversions to/from decimal | P0 | Not Started |

## Technical Design

### Type Definition

```csharp
namespace AccountServicing.Domain.Primitives;

public readonly record struct Money : IComparable<Money>
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static Money Zero => new(0m);
}
```

### Design Decisions

1. **`readonly record struct`**: Provides value semantics, immutability, and auto-generated equality
2. **Single `Amount` property**: Currency is tracked at Account level, not per-Money instance
3. **`IComparable<Money>`**: Enables sorting and range comparisons
4. **Explicit `Zero` static property**: Common pattern for additive identity

## Acceptance Criteria

- [ ] Money can be instantiated with any decimal value
- [ ] Money.Zero returns a Money with Amount = 0
- [ ] Two Money instances with same Amount are equal
- [ ] Money operations return new Money instances (immutable)
- [ ] ToString() returns formatted decimal with 2 decimal places

## Test Cases

```csharp
// Construction
new Money(100.50m).Amount == 100.50m
Money.Zero.Amount == 0m

// Equality
new Money(100m) == new Money(100m)
new Money(100m) != new Money(200m)
```

---

*Last Updated: 2026-02-03*
