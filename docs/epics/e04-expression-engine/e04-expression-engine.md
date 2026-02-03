# E04: Expression Engine

> **Status**: Not Started
> **Priority**: P0
> **Dependencies**: [E03: Runtime Model](../e03-runtime-model/e03-runtime-model.md)
> **Epic Owner**: TBD

## Overview

Implement the expression engine using Flee library for evaluating business rule expressions at runtime. Provides access to account state, configuration, and banking calculation functions.

## Goals

1. Integrate Flee expression evaluation library
2. Expose account and configuration to expressions
3. Provide banking calculation functions
4. Support expression compilation and caching

## Features

| Feature | Description | Priority | Status |
|---------|-------------|----------|--------|
| [F01: Expression Engine Interface](features/f01-expression-engine-interface/f01-expression-engine-interface.md) | IExpressionEngine abstraction | P0 | Not Started |
| [F02: Flee Implementation](features/f02-flee-implementation/f02-flee-implementation.md) | FleeExpressionEngine | P0 | Not Started |
| [F03: Banking Functions](features/f03-banking-functions/f03-banking-functions.md) | Financial calculation functions | P0 | Not Started |

## Technical Context

### Namespace

```
AccountServicing.Domain.Expressions
```

### Expression Context

Expressions have access to:
- `account` - Account instance with positions, properties, dates
- `accountType` - AccountType configuration with rate types
- `value_date` - Current processing date
- `transaction` - Trigger transaction (for triggered transactions)

### Example Expressions

```
// Interest accrual
account.current * accountType.interest.GetRate(value_date, account.current) / 365

// Withholding tax on capitalized interest
transaction.Amount * account.withholdingTax[value_date]

// Schedule start date
account.start_date.AddMonths(1)
```

## Acceptance Criteria

- [ ] Expressions evaluate correctly with account context
- [ ] Banking functions are available in expressions
- [ ] Expressions can access positions, properties, dates
- [ ] Rate type lookups work in expressions
- [ ] Type mismatches throw clear errors

---

*Last Updated: 2026-02-03*
