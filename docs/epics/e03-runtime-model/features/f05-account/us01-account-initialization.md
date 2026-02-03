# US01: Account Initialization

> **Status**: Not Started
> **Parent Feature**: [F05: Account](f05-account.md)
> **Story Points**: 3

## User Story

**As an** account manager
**I want** to initialize accounts from configuration
**So that** accounts have correct positions and schedules

## Acceptance Criteria

### Initialize Method
- [ ] Creates Position for each referenced position type
- [ ] Evaluates ScheduleType expressions to create Schedules
- [ ] Creates Instalments from InstalmentType if present
- [ ] Validates required properties are set
- [ ] Validates required dates are set

### Position Creation
- [ ] Scans TransactionType.PositionRules for position names
- [ ] Creates Position with Money.Zero for each

### Schedule Creation
- [ ] Evaluates StartDateExpression
- [ ] Evaluates IntervalExpression
- [ ] Evaluates optional End/Repeat expressions

## Test Cases

```csharp
var account = new Account(expressionEngine)
{
    StartDate = new DateOnly(2024, 1, 1),
    AccountTypeName = "savingsAccount"
};

account.Properties["monthlyFee"] = 5.00m;
account.Initialize(accountType);

// Positions created
Assert.True(account.Positions.ContainsKey("current"));
Assert.True(account.Positions.ContainsKey("accrued"));
Assert.Equal(Money.Zero, account.Positions["current"].Amount);

// Schedules created
Assert.True(account.Schedules.ContainsKey("accrual"));
Assert.True(account.Schedules.ContainsKey("compounding"));
```

---

*Last Updated: 2026-02-03*
