# US01: Start and End of Day

> **Status**: Not Started
> **Parent Feature**: [F01: Day Processing](f01-day-processing.md)
> **Story Points**: 3

## User Story

**As a** valuation engine
**I want** to process daily scheduled transactions
**So that** interest accrues and fees post correctly

## Acceptance Criteria

### StartOfDay
- [ ] Processes all StartOfDay scheduled transactions
- [ ] Evaluates amount expressions with current state
- [ ] Creates transactions for due schedules only

### EndOfDay
- [ ] Processes all EndOfDay scheduled transactions
- [ ] Accrual transactions execute after external activity
- [ ] Capitalization happens at month end

### Transaction Creation
- [ ] Amount expression evaluated in context
- [ ] Non-zero amounts create transactions
- [ ] Zero amounts skip transaction creation
- [ ] MaximumPrecision respected (no rounding)

## Test Cases

```csharp
var valuation = new AccountValuation(account, accountType, engine, today, trace: true);

// Day 1: Initial deposit + accrual
valuation.StartOfDay(new DateOnly(2024, 1, 1));
// External deposit of 10000 processed
valuation.EndOfDay(new DateOnly(2024, 1, 1));

// Verify daily accrual posted
var accrualTx = account.Transactions.Last();
Assert.Equal("interestAccrued", accrualTx.TransactionType);
Assert.True(accrualTx.Amount > Money.Zero);
```

---

*Last Updated: 2026-02-03*
