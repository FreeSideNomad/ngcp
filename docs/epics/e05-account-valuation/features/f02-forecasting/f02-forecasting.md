# F02: Forecasting

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E05: Account Valuation](../../e05-account-valuation.md)

## Overview

Implement the `Forecast` method that iterates through a date range, processing each day.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Multi-Day Forecast](us01-multi-day-forecast.md) | Forecast from start to end date | P0 | Not Started |

## Technical Design

```csharp
public void Forecast(
    DateOnly toValueDate,
    IReadOnlyDictionary<DateOnly, List<ExternalTransaction>> externalTransactions)
{
    var valueDate = _account.StartDate;

    StartOfDay(valueDate);
    ProcessExternalTransactions(valueDate, externalTransactions);

    while (valueDate < toValueDate)
    {
        EndOfDay(valueDate);
        valueDate = valueDate.AddDays(1);
        StartOfDay(valueDate);
        ProcessExternalTransactions(valueDate, externalTransactions);
    }
}
```

## Acceptance Criteria

- [ ] Processes every day from start to end
- [ ] External transactions integrate at correct dates
- [ ] Final balances match expected values
- [ ] Performance acceptable for year-long forecasts

---

*Last Updated: 2026-02-03*
