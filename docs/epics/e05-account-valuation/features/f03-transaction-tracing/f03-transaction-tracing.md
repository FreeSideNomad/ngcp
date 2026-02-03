# F03: Transaction Tracing

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E05: Account Valuation](../../e05-account-valuation.md)

## Overview

Implement transaction tracing for audit and debugging, capturing each transaction with resulting position states.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Trace Recording](us01-trace-recording.md) | Record transaction traces | P0 | Not Started |

## Technical Design

```csharp
public sealed record TransactionTrace
{
    public required Transaction Transaction { get; init; }
    public required IReadOnlyDictionary<string, Money> Positions { get; init; }
}

// In AccountValuation
private readonly List<TransactionTrace> _traceList = new();
public IReadOnlyList<TransactionTrace> TraceList => _traceList;
```

## Acceptance Criteria

- [ ] Tracing is optional (enabled via constructor flag)
- [ ] Each transaction captures position state after
- [ ] Trace list accessible for inspection
- [ ] Useful for debugging and reconciliation

---

*Last Updated: 2026-02-03*
