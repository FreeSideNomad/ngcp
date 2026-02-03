# US02: Type Lookup Methods

> **Status**: Not Started
> **Parent Feature**: [F10: Account Type](f10-account-type.md)
> **Story Points**: 2

## User Story

**As a** transaction processor
**I want** to look up configuration types by name
**So that** I can process transactions correctly

## Description

Implement lookup methods on AccountType for finding child configuration types by name.

## Acceptance Criteria

### GetTransactionType
- [ ] Returns TransactionType with matching name
- [ ] Throws InvalidOperationException if not found

### GetRateType
- [ ] Returns RateType with matching name
- [ ] Throws InvalidOperationException if not found

### GetTriggeredTransaction
- [ ] Returns TriggeredTransaction for trigger type name
- [ ] Returns null if no trigger configured (not an error)

### GetScheduleType
- [ ] Returns ScheduleType with matching name
- [ ] Throws InvalidOperationException if not found

## Implementation

```csharp
/// <summary>Gets a transaction type by name.</summary>
public TransactionType GetTransactionType(string name) =>
    TransactionTypes.FirstOrDefault(t => t.Name == name)
    ?? throw new InvalidOperationException($"Transaction type '{name}' not found");

/// <summary>Gets a rate type by name.</summary>
public RateType GetRateType(string name) =>
    RateTypes.TryGetValue(name, out var rate)
        ? rate
        : throw new InvalidOperationException($"Rate type '{name}' not found");

/// <summary>Gets a triggered transaction for the specified trigger type.</summary>
public TriggeredTransaction? GetTriggeredTransaction(string triggerTypeName) =>
    TriggeredTransactions.FirstOrDefault(t => t.TriggerTransactionTypeName == triggerTypeName);

/// <summary>Gets a schedule type by name.</summary>
public ScheduleType GetScheduleType(string name) =>
    ScheduleTypes.FirstOrDefault(s => s.Name == name)
    ?? throw new InvalidOperationException($"Schedule type '{name}' not found");
```

## Test Cases

```csharp
var accountType = CreateTestAccountType();

// GetTransactionType - found
var deposit = accountType.GetTransactionType("deposit");
Assert.Equal("deposit", deposit.Name);

// GetTransactionType - not found
Assert.Throws<InvalidOperationException>(() =>
    accountType.GetTransactionType("nonexistent"));

// GetRateType - found
var interest = accountType.GetRateType("interest");
Assert.Equal("interest", interest.Name);

// GetTriggeredTransaction - found
var trigger = accountType.GetTriggeredTransaction("capitalized");
Assert.NotNull(trigger);
Assert.Equal("withholdingTax", trigger.GeneratedTransactionType);

// GetTriggeredTransaction - not found (returns null)
var noTrigger = accountType.GetTriggeredTransaction("deposit");
Assert.Null(noTrigger);

// GetScheduleType - found
var accrual = accountType.GetScheduleType("accrual");
Assert.Equal("accrual", accrual.Name);
```

## Performance Note

- RateTypes uses dictionary for O(1) lookup
- Other types use FirstOrDefault (O(n) but small collections)
- Consider IndexBy() if collections grow large

---

*Last Updated: 2026-02-03*
