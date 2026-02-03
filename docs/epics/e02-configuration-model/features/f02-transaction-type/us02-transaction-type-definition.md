# US02: Transaction Type Definition

> **Status**: Not Started
> **Parent Feature**: [F02: Transaction Type](f02-transaction-type.md)
> **Story Points**: 2

## User Story

**As a** product configurator
**I want** to define transaction types with their position rules
**So that** accounts can process specific transaction operations

## Description

Implement the TransactionType record with Name, Label, PositionRules collection, and MaximumPrecision flag.

## Acceptance Criteria

### Construction
- [ ] TransactionType requires Name (string)
- [ ] TransactionType requires Label (string)
- [ ] PositionRules defaults to empty list
- [ ] MaximumPrecision defaults to false

### Position Rules
- [ ] Multiple PositionRules can be specified
- [ ] Each rule affects a different position
- [ ] Rules are applied in order

### Maximum Precision
- [ ] When true, amounts are not rounded during processing
- [ ] Used for accrual transactions

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record TransactionType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Rules defining how this transaction affects positions.</summary>
    public IReadOnlyList<PositionRule> PositionRules { get; init; } = [];

    /// <summary>
    /// If true, amounts are not rounded during processing.
    /// Used for accrual calculations that accumulate small amounts.
    /// </summary>
    public bool MaximumPrecision { get; init; } = false;
}
```

## YAML Examples

### Simple Transaction

```yaml
- name: deposit
  label: Deposit
  position_rules:
    - operation: credit
      position_type_name: current
```

### Multi-Position Transaction

```yaml
- name: interestCapitalized
  label: Interest Capitalized
  position_rules:
    - operation: credit
      position_type_name: current
    - operation: debit
      position_type_name: accrued
```

### Accrual Transaction

```yaml
- name: interestAccrued
  label: Interest Accrued
  maximum_precision: true
  position_rules:
    - operation: credit
      position_type_name: accrued
```

## Test Cases

```csharp
var deposit = new TransactionType
{
    Name = "deposit",
    Label = "Deposit",
    PositionRules = [
        new PositionRule { Operation = TransactionOperation.Credit, PositionTypeName = "current" }
    ]
};

Assert.Equal("deposit", deposit.Name);
Assert.Single(deposit.PositionRules);
Assert.False(deposit.MaximumPrecision);
```

---

*Last Updated: 2026-02-03*
