# F02: Flee Implementation

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E04: Expression Engine](../../e04-expression-engine.md)

## Overview

Implement `FleeExpressionEngine` using the Flee library for runtime expression evaluation.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Flee Engine Implementation](us01-flee-engine-implementation.md) | Implement FleeExpressionEngine | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Expressions;

public sealed class FleeExpressionEngine : IExpressionEngine
{
    public T Evaluate<T>(string expression, ExpressionContext context)
    {
        var fleeContext = CreateFleeContext(context);
        var compiled = fleeContext.CompileGeneric<T>(expression);
        return compiled.Evaluate();
    }
}
```

### Variable Bindings

| Expression Variable | Bound To |
|---------------------|----------|
| `account` | AccountExpressionWrapper |
| `accountType` | AccountTypeExpressionWrapper |
| `value_date` | DateOnly |
| `transaction` | Transaction (if triggered) |

## Acceptance Criteria

- [ ] Flee expressions evaluate correctly
- [ ] Account properties accessible via wrappers
- [ ] Math functions available (Math.Round, etc.)
- [ ] Banking functions registered

---

*Last Updated: 2026-02-03*
