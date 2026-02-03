# US01: Trace Recording

> **Status**: Not Started
> **Parent Feature**: [F03: Transaction Tracing](f03-transaction-tracing.md)
> **Story Points**: 2

## User Story

**As a** developer
**I want** to trace transaction processing
**So that** I can debug calculation issues

## Acceptance Criteria

### Trace Enablement
- [ ] `trace: true` in constructor enables tracing
- [ ] `trace: false` skips recording (performance)

### Trace Content
- [ ] Each trace has the Transaction
- [ ] Each trace has position balances after
- [ ] Ordered by processing sequence

### Trace Output
- [ ] ToString() provides readable format
- [ ] Format: "date type amount positions..."

## Test Cases

```csharp
var valuation = new AccountValuation(
    account, accountType, engine,
    actionDate: today,
    trace: true);

valuation.Forecast(endDate, externals);

foreach (var trace in valuation.TraceList.Take(5))
{
    Console.WriteLine(trace);
    // Output: 2024-01-01 deposit 10000.00 current=10000.00, accrued=0.00
}

Assert.True(valuation.TraceList.Count > 0);
```

---

*Last Updated: 2026-02-03*
