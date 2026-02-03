# US01: Position Operations

> **Status**: Not Started
> **Parent Feature**: [F01: Position](f01-position.md)
> **Story Points**: 2

## User Story

**As a** transaction processor
**I want** to apply operations to positions
**So that** balances are updated correctly

## Acceptance Criteria

### ApplyOperation
- [ ] Credit(100) on Position(0) → Position(100)
- [ ] Credit(50) on Position(100) → Position(150)
- [ ] Debit(30) on Position(100) → Position(70)
- [ ] Debit(150) on Position(100) → Position(-50)
- [ ] Set(200) on Position(100) → Position(200)

### Copy
- [ ] Creates independent Position with same Amount
- [ ] Changes to copy don't affect original

### Reset
- [ ] Sets Amount to Money.Zero

## Test Cases

```csharp
var position = new Position();
Assert.Equal(Money.Zero, position.Amount);

position.ApplyOperation(TransactionOperation.Credit, new Money(100));
Assert.Equal(new Money(100), position.Amount);

position.ApplyOperation(TransactionOperation.Debit, new Money(30));
Assert.Equal(new Money(70), position.Amount);

var copy = position.Copy();
position.ApplyOperation(TransactionOperation.Credit, new Money(10));
Assert.Equal(new Money(80), position.Amount);
Assert.Equal(new Money(70), copy.Amount); // unchanged

position.Reset();
Assert.Equal(Money.Zero, position.Amount);
```

---

*Last Updated: 2026-02-03*
