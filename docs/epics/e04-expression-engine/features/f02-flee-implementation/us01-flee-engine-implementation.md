# US01: Flee Engine Implementation

> **Status**: Not Started
> **Parent Feature**: [F02: Flee Implementation](f02-flee-implementation.md)
> **Story Points**: 5

## User Story

**As a** system integrator
**I want** Flee-based expression evaluation
**So that** configuration expressions execute correctly

## Acceptance Criteria

### Expression Evaluation
- [ ] Simple arithmetic: `100 * 0.05 / 365`
- [ ] Account access: `account.current`
- [ ] Rate lookup: `accountType.interest.GetRate(value_date, account.current)`
- [ ] Date operations: `account.start_date.AddMonths(1)`

### Context Binding
- [ ] account binds to AccountExpressionWrapper
- [ ] accountType binds to AccountTypeExpressionWrapper
- [ ] value_date binds to DateOnly
- [ ] transaction binds when present

### Error Handling
- [ ] Syntax errors throw with expression text
- [ ] Missing variables throw descriptive errors
- [ ] Type mismatch errors are clear

## Test Cases

```csharp
var engine = new FleeExpressionEngine();
var context = CreateTestContext();

// Simple arithmetic
var result = engine.Evaluate<decimal>("100 * 0.05", context);
Assert.Equal(5m, result);

// Account position access
context.Account.Positions["current"].ApplyOperation(
    TransactionOperation.Set, new Money(10000));
var balance = engine.Evaluate<decimal>("account.current", context);
Assert.Equal(10000m, balance);

// Rate lookup
var rate = engine.Evaluate<decimal>(
    "accountType.interest.GetRate(value_date, account.current)", context);
Assert.True(rate > 0);
```

---

*Last Updated: 2026-02-03*
