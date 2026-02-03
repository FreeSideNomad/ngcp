# US02: Transaction Posting

> **Status**: Not Started
> **Parent Feature**: [F05: Account](f05-account.md)
> **Story Points**: 2

## User Story

**As a** transaction processor
**I want** to post transactions to accounts
**So that** positions are updated correctly

## Acceptance Criteria

### AddTransaction Method
- [ ] Applies each PositionRule to corresponding Position
- [ ] Adds transaction to Transactions list
- [ ] Returns dictionary of updated position balances

### Position Rule Application
- [ ] Credit → Position.ApplyOperation(Credit, amount)
- [ ] Debit → Position.ApplyOperation(Debit, amount)
- [ ] Set → Position.ApplyOperation(Set, amount)

### Multi-Position Transactions
- [ ] All rules applied in order
- [ ] All affected positions returned

## Test Cases

```csharp
var account = CreateInitializedAccount();
account.Positions["current"].ApplyOperation(TransactionOperation.Set, new Money(1000));

var transaction = new Transaction
{
    ActionDate = DateOnly.FromDateTime(DateTime.Today),
    ValueDate = new DateOnly(2024, 6, 15),
    TransactionType = "deposit",
    Amount = new Money(500),
    SystemGenerated = false
};

var depositType = accountType.GetTransactionType("deposit");
var updated = account.AddTransaction(transaction, depositType);

Assert.Equal(new Money(1500), account.Positions["current"].Amount);
Assert.Equal(new Money(1500), updated["current"]);
Assert.Single(account.Transactions);
```

---

*Last Updated: 2026-02-03*
