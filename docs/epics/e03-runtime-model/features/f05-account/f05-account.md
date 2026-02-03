# F05: Account

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E03: Runtime Model](../../e03-runtime-model.md)

## Overview

Implement the `Account` runtime class that holds positions, schedules, transactions, and properties for an account instance.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Account Initialization](us01-account-initialization.md) | Initialize from AccountType | P0 | Not Started |
| [US02: Transaction Posting](us02-transaction-posting.md) | Add transaction and update positions | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Runtime;

public sealed class Account
{
    public required DateOnly StartDate { get; init; }
    public required string AccountTypeName { get; init; }

    public Dictionary<string, Position> Positions { get; } = new();
    public Dictionary<string, PropertyValue<decimal>> ValueDatedProperties { get; } = new();
    public Dictionary<string, object> Properties { get; } = new();
    public Dictionary<string, DateOnly> Dates { get; } = new();
    public Dictionary<string, Schedule> Schedules { get; } = new();
    public List<Transaction> Transactions { get; } = new();
    public Dictionary<string, Instalment> Instalments { get; } = new();

    public void Initialize(AccountType accountType);
    public Dictionary<string, Money> AddTransaction(Transaction transaction, TransactionType type);
}
```

## Acceptance Criteria

- [ ] Account holds all runtime state
- [ ] Initialize creates positions and schedules from AccountType
- [ ] AddTransaction applies position rules
- [ ] Properties validated against PropertyTypes

---

*Last Updated: 2026-02-03*
