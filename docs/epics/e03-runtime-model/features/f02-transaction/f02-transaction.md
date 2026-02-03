# F02: Transaction

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E03: Runtime Model](../../e03-runtime-model.md)

## Overview

Implement the `Transaction` and `ExternalTransaction` runtime records representing posted and pending transactions.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Transaction Record](us01-transaction-record.md) | Immutable posted transaction | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Runtime;

public sealed record Transaction
{
    public required DateOnly ActionDate { get; init; }
    public required DateOnly ValueDate { get; init; }
    public required string TransactionType { get; init; }
    public required Money Amount { get; init; }
    public required bool SystemGenerated { get; init; }

    public ExternalTransaction ToExternalTransaction() => new()
    {
        TransactionTypeName = TransactionType,
        Amount = Amount,
        ValueDate = ValueDate
    };
}

public sealed record ExternalTransaction
{
    public required string TransactionTypeName { get; init; }
    public required Money Amount { get; init; }
    public required DateOnly ValueDate { get; init; }
}
```

## Acceptance Criteria

- [ ] Transaction is immutable (record)
- [ ] SystemGenerated distinguishes auto vs manual
- [ ] ExternalTransaction for input processing
- [ ] ToExternalTransaction enables re-processing

---

*Last Updated: 2026-02-03*
