# F01: Expression Engine Interface

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E04: Expression Engine](../../e04-expression-engine.md)

## Overview

Define the `IExpressionEngine` interface and `ExpressionContext` for expression evaluation abstraction.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Interface Definition](us01-interface-definition.md) | Define IExpressionEngine and ExpressionContext | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Expressions;

public interface IExpressionEngine
{
    T Evaluate<T>(string expression, ExpressionContext context);
    CompiledExpression<T> Compile<T>(string expression);
}

public sealed class ExpressionContext
{
    public required Account Account { get; init; }
    public required AccountType AccountType { get; init; }
    public required DateOnly ValueDate { get; init; }
    public Transaction? TriggerTransaction { get; init; }
}
```

## Acceptance Criteria

- [ ] Interface enables testability via mocking
- [ ] Context provides all data needed for expressions
- [ ] Evaluate returns typed result
- [ ] Compile enables reuse of parsed expressions

---

*Last Updated: 2026-02-03*
