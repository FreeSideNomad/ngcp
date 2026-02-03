# US01: Transaction Operation

> **Status**: Not Started
> **Parent Feature**: [F05: Transaction Enums](f05-transaction-enums.md)
> **Story Points**: 1

## User Story

**As a** transaction processor
**I want** to specify how a transaction affects a position
**So that** balances are modified correctly

## Description

Define the `TransactionOperation` enumeration with Credit, Debit, and Set operations.

## Acceptance Criteria

### Enum Values
- [ ] `Credit` - Increases the position balance
- [ ] `Debit` - Decreases the position balance
- [ ] `Set` - Replaces the position balance

### Documentation
- [ ] Each value has XML documentation

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

/// <summary>
/// Operations that can be applied to positions.
/// </summary>
public enum TransactionOperation
{
    /// <summary>Increase the position balance.</summary>
    Credit,

    /// <summary>Decrease the position balance.</summary>
    Debit,

    /// <summary>Replace the position balance with the transaction amount.</summary>
    Set
}
```

## Operation Semantics

| Operation | Formula | Starting | Amount | Result |
|-----------|---------|----------|--------|--------|
| Credit | balance + amount | 100 | 50 | 150 |
| Debit | balance - amount | 100 | 50 | 50 |
| Set | amount | 100 | 50 | 50 |

## Usage in Position Rules

```yaml
transaction_types:
  - name: deposit
    position_rules:
      - operation: credit
        position_type_name: current

  - name: withdrawal
    position_rules:
      - operation: debit
        position_type_name: current

  - name: interest_capitalized
    position_rules:
      - operation: credit      # Add to current
        position_type_name: current
      - operation: debit       # Remove from accrued
        position_type_name: accrued
```

## Notes

- Credit/Debit are relative operations (add/subtract)
- Set is an absolute operation (replace)
- Set is rarely used; primarily for adjustments
- A single transaction can have multiple position rules

---

*Last Updated: 2026-02-03*
