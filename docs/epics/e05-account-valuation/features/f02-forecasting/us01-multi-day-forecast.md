# US01: Multi-Day Forecast

> **Status**: Not Started
> **Parent Feature**: [F02: Forecasting](f02-forecasting.md)
> **Story Points**: 3

## User Story

**As an** account analyst
**I want** to forecast account state over time
**So that** I can project balances and interest

## Acceptance Criteria

### Forecast Loop
- [ ] Starts at account.StartDate
- [ ] Ends at toValueDate
- [ ] Processes StartOfDay → External → EndOfDay each day

### External Transactions
- [ ] Integrated at correct value dates
- [ ] Multiple transactions per day supported
- [ ] Order within day preserved

### State Management
- [ ] InitAccount resets for re-forecasting
- [ ] Positions reset to zero
- [ ] Transactions cleared

## Test Cases

```csharp
var valuation = CreateValuation();

// Deposit on day 1
var externals = new Dictionary<DateOnly, List<ExternalTransaction>>
{
    [new DateOnly(2024, 1, 1)] = [
        new ExternalTransaction
        {
            TransactionTypeName = "deposit",
            Amount = new Money(10000),
            ValueDate = new DateOnly(2024, 1, 1)
        }
    ]
};

valuation.Forecast(new DateOnly(2024, 12, 31), externals);

// Verify year-end balance (principal + interest - fees)
Assert.True(account.Positions["current"].Amount > new Money(10000));
```

---

*Last Updated: 2026-02-03*
