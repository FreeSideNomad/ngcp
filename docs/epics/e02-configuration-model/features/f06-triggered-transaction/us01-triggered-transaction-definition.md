# US01: Triggered Transaction Definition

> **Status**: Not Started
> **Parent Feature**: [F06: Triggered Transaction](f06-triggered-transaction.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to define triggered transactions
**So that** cascade transactions are automatically generated

## Description

Implement the TriggeredTransaction record that defines which transaction type triggers another.

## Acceptance Criteria

### Required Properties
- [ ] TriggerTransactionTypeName (string) - the transaction that triggers
- [ ] GeneratedTransactionType (string) - the transaction to generate
- [ ] AmountExpression (string) - expression for generated amount

### Expression Context
- [ ] Expression has access to `transaction` (the trigger)
- [ ] Expression has access to `account`
- [ ] Expression has access to `accountType`
- [ ] Expression has access to `value_date`

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record TriggeredTransaction
{
    /// <summary>Name of the transaction type that triggers this.</summary>
    public required string TriggerTransactionTypeName { get; init; }

    /// <summary>Name of the transaction type to generate.</summary>
    public required string GeneratedTransactionType { get; init; }

    /// <summary>
    /// Expression evaluating to the transaction amount.
    /// Has access to 'transaction' (the trigger), 'account', 'accountType', 'value_date'.
    /// </summary>
    public required string AmountExpression { get; init; }
}
```

## YAML Example

### Withholding Tax on Interest Capitalization

```yaml
triggered_transactions:
  - trigger_transaction_type_name: capitalized
    generated_transaction_type: withholdingTax
    amount_expression: "transaction.Amount * account.withholdingTax[value_date]"
```

### VAT on Fees

```yaml
triggered_transactions:
  - trigger_transaction_type_name: fee
    generated_transaction_type: feeVAT
    amount_expression: "transaction.Amount * 0.15"
```

## Test Cases

```csharp
var triggered = new TriggeredTransaction
{
    TriggerTransactionTypeName = "capitalized",
    GeneratedTransactionType = "withholdingTax",
    AmountExpression = "transaction.Amount * 0.15"
};

Assert.Equal("capitalized", triggered.TriggerTransactionTypeName);
Assert.Equal("withholdingTax", triggered.GeneratedTransactionType);
```

## Processing Flow

```
1. InterestCapitalized posted (amount: $100)
      │
      ▼
2. Check for triggered transaction
      │
      ▼
3. Found: withholdingTax triggered by capitalized
      │
      ▼
4. Evaluate: transaction.Amount * 0.15 = $15
      │
      ▼
5. Post: withholdingTax $15
```

---

*Last Updated: 2026-02-03*
