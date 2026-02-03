# E05: Account Valuation

> **Status**: Not Started
> **Priority**: P0
> **Dependencies**: [E04: Expression Engine](../e04-expression-engine/e04-expression-engine.md)
> **Epic Owner**: TBD

## Overview

Implement the `AccountValuation` class that orchestrates account forecasting and transaction processing. Processes accounts day-by-day, executing scheduled and triggered transactions.

## Goals

1. Process accounts through date ranges
2. Execute scheduled transactions on due dates
3. Handle triggered transactions (cascades)
4. Support transaction tracing for debugging
5. Enable re-forecasting with different scenarios

## Features

| Feature | Description | Priority | Status |
|---------|-------------|----------|--------|
| [F01: Day Processing](features/f01-day-processing/f01-day-processing.md) | StartOfDay/EndOfDay processing | P0 | Not Started |
| [F02: Forecasting](features/f02-forecasting/f02-forecasting.md) | Multi-day forecast iteration | P0 | Not Started |
| [F03: Transaction Tracing](features/f03-transaction-tracing/f03-transaction-tracing.md) | Audit trail for debugging | P0 | Not Started |

## Technical Context

### Processing Order

```
For each day from StartDate to EndDate:
1. StartOfDay scheduled transactions
2. External transactions (deposits, withdrawals)
3. EndOfDay scheduled transactions
4. For each transaction:
   - Apply position rules
   - Check for triggered transactions
   - Process triggers recursively
```

## Acceptance Criteria

- [ ] Forecast produces correct balances for savings account
- [ ] Scheduled transactions fire on correct dates
- [ ] Triggered transactions cascade correctly
- [ ] Trace output matches transaction history
- [ ] External transactions integrate correctly

---

*Last Updated: 2026-02-03*
