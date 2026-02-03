# US01: Position Rule

> **Status**: Not Started
> **Parent Feature**: [F02: Transaction Type](f02-transaction-type.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to define how a transaction affects a position
**So that** transaction posting updates the correct balances

## Description

Implement the PositionRule record that binds an operation (Credit/Debit/Set) to a position type name.

## Acceptance Criteria

### Construction
- [ ] PositionRule requires Operation (TransactionOperation)
- [ ] PositionRule requires PositionTypeName (string)
- [ ] Properties are accessible after construction

### Immutability
- [ ] PositionRule is a sealed record
- [ ] Properties have init-only setters

### Equality
- [ ] Two PositionRules with same Operation and PositionTypeName are equal

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record PositionRule
{
    /// <summary>The operation to apply (Credit, Debit, Set).</summary>
    public required TransactionOperation Operation { get; init; }

    /// <summary>Name of the position type to affect.</summary>
    public required string PositionTypeName { get; init; }
}
```

## YAML Example

```yaml
position_rules:
  - operation: credit
    position_type_name: current
  - operation: debit
    position_type_name: accrued
```

## Test Cases

```csharp
var rule = new PositionRule
{
    Operation = TransactionOperation.Credit,
    PositionTypeName = "current"
};

Assert.Equal(TransactionOperation.Credit, rule.Operation);
Assert.Equal("current", rule.PositionTypeName);
```

---

*Last Updated: 2026-02-03*
