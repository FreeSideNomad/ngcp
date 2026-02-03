# US01: Account Type Definition

> **Status**: Not Started
> **Parent Feature**: [F10: Account Type](f10-account-type.md)
> **Story Points**: 2

## User Story

**As a** product configurator
**I want** to define complete account types
**So that** I can configure financial products

## Description

Implement the AccountType class with all configuration collections.

## Acceptance Criteria

### Required Properties
- [ ] Name (string) - unique product code
- [ ] Label (string) - display name

### Collections
- [ ] PositionTypes - list of position types
- [ ] TransactionTypes - list of transaction types
- [ ] DateTypes - list of date type definitions
- [ ] RateTypes - dictionary of rate types (keyed by name)
- [ ] ScheduleTypes - list of schedule types
- [ ] ScheduledTransactions - list of scheduled transactions
- [ ] TriggeredTransactions - list of triggered transactions
- [ ] PropertyTypes - list of property types

### Optional
- [ ] InstalmentType - nullable instalment configuration

### Defaults
- [ ] All collections default to empty (not null)

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed class AccountType
{
    /// <summary>Unique product code.</summary>
    public required string Name { get; init; }

    /// <summary>Display name for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Position types (balance buckets).</summary>
    public IReadOnlyList<PositionType> PositionTypes { get; init; } = [];

    /// <summary>Transaction types.</summary>
    public IReadOnlyList<TransactionType> TransactionTypes { get; init; } = [];

    /// <summary>Named date fields.</summary>
    public IReadOnlyList<DateTypeDefinition> DateTypes { get; init; } = [];

    /// <summary>Rate types keyed by name.</summary>
    public IReadOnlyDictionary<string, RateType> RateTypes { get; init; } =
        new Dictionary<string, RateType>();

    /// <summary>Schedule types.</summary>
    public IReadOnlyList<ScheduleType> ScheduleTypes { get; init; } = [];

    /// <summary>Scheduled transactions.</summary>
    public IReadOnlyList<ScheduledTransaction> ScheduledTransactions { get; init; } = [];

    /// <summary>Triggered transactions.</summary>
    public IReadOnlyList<TriggeredTransaction> TriggeredTransactions { get; init; } = [];

    /// <summary>Property types.</summary>
    public IReadOnlyList<PropertyType> PropertyTypes { get; init; } = [];

    /// <summary>Instalment configuration (for loan products).</summary>
    public InstalmentType? InstalmentType { get; init; }
}
```

## Test Cases

```csharp
var accountType = new AccountType
{
    Name = "savingsAccount",
    Label = "Savings Account",
    PositionTypes = [
        new PositionType { Name = "current", Label = "Current Balance" },
        new PositionType { Name = "accrued", Label = "Interest Accrued" }
    ],
    TransactionTypes = [
        new TransactionType { Name = "deposit", Label = "Deposit", ... }
    ]
};

Assert.Equal("savingsAccount", accountType.Name);
Assert.Equal(2, accountType.PositionTypes.Count);
Assert.Null(accountType.InstalmentType);
```

---

*Last Updated: 2026-02-03*
