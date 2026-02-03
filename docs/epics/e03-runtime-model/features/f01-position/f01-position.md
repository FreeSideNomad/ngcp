# F01: Position

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E03: Runtime Model](../../e03-runtime-model.md)

## Overview

Implement the `Position` runtime class that represents a balance bucket within an account at runtime.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Position Operations](us01-position-operations.md) | Apply Credit/Debit/Set operations | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Runtime;

public sealed class Position
{
    public Money Amount { get; private set; } = Money.Zero;

    public void ApplyOperation(TransactionOperation operation, Money amount)
    {
        Amount = operation switch
        {
            TransactionOperation.Credit => Amount + amount,
            TransactionOperation.Debit => Amount - amount,
            TransactionOperation.Set => amount,
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };
    }

    public Position Copy() => new() { Amount = Amount };
    public void Reset() => Amount = Money.Zero;
}
```

## Acceptance Criteria

- [ ] Credit increases balance
- [ ] Debit decreases balance
- [ ] Set replaces balance
- [ ] Copy creates independent clone
- [ ] Reset returns to zero

---

*Last Updated: 2026-02-03*
