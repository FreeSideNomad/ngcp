# US01: Interface Definition

> **Status**: Not Started
> **Parent Feature**: [F01: Expression Engine Interface](f01-expression-engine-interface.md)
> **Story Points**: 2

## User Story

**As a** domain developer
**I want** an expression engine abstraction
**So that** business rules can be evaluated dynamically

## Acceptance Criteria

### IExpressionEngine
- [ ] `Evaluate<T>(expression, context)` evaluates and returns result
- [ ] `Compile<T>(expression)` returns reusable compiled expression

### ExpressionContext
- [ ] Account - the account being processed
- [ ] AccountType - configuration for the account
- [ ] ValueDate - current processing date
- [ ] TriggerTransaction - optional trigger (for triggered transactions)

## Implementation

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

public sealed class CompiledExpression<T>
{
    public T Evaluate();
}
```

---

*Last Updated: 2026-02-03*
