# US01: Transaction Record

> **Status**: Not Started
> **Parent Feature**: [F02: Transaction](f02-transaction.md)
> **Story Points**: 1

## User Story

**As a** ledger system
**I want** immutable transaction records
**So that** the audit trail is preserved

## Acceptance Criteria

### Transaction Properties
- [ ] ActionDate - when transaction was initiated
- [ ] ValueDate - accounting effective date
- [ ] TransactionType - name reference
- [ ] Amount - transaction amount
- [ ] SystemGenerated - true if auto-generated

### ExternalTransaction
- [ ] TransactionTypeName
- [ ] Amount
- [ ] ValueDate

### Conversion
- [ ] ToExternalTransaction creates matching ExternalTransaction

## Test Cases

```csharp
var transaction = new Transaction
{
    ActionDate = new DateOnly(2024, 6, 15),
    ValueDate = new DateOnly(2024, 6, 15),
    TransactionType = "deposit",
    Amount = new Money(1000),
    SystemGenerated = false
};

Assert.False(transaction.SystemGenerated);

var external = transaction.ToExternalTransaction();
Assert.Equal("deposit", external.TransactionTypeName);
Assert.Equal(new Money(1000), external.Amount);
```

---

*Last Updated: 2026-02-03*
