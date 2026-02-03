# US02: Range Containment

> **Status**: Not Started
> **Parent Feature**: [F02: Rate Tier](f02-rate-tier.md)
> **Story Points**: 1

## User Story

**As a** rate lookup service
**I want** to check if an amount falls within a rate tier's range
**So that** I can find the applicable rate for a given balance

## Description

Implement a `Contains` method that determines if a specified amount falls within the tier's range boundaries (inclusive).

## Acceptance Criteria

### Contains Method
- [ ] `Contains(amount)` returns `true` when `FromAmount <= amount <= ToAmount`
- [ ] `Contains(amount)` returns `false` when `amount < FromAmount`
- [ ] `Contains(amount)` returns `false` when `amount > ToAmount`

### Boundary Conditions
- [ ] Amount exactly equal to FromAmount returns `true`
- [ ] Amount exactly equal to ToAmount returns `true`
- [ ] Amount one cent below FromAmount returns `false`
- [ ] Amount one cent above ToAmount returns `false`

### Edge Cases
- [ ] Zero amount with FromAmount=0 returns `true`
- [ ] Negative amounts work correctly
- [ ] Very large amounts work correctly

## Implementation

```csharp
public bool Contains(decimal amount) =>
    amount >= FromAmount && amount <= ToAmount;
```

## Test Data

| Tier (From-To) | Amount | Expected |
|----------------|--------|----------|
| 0 - 10000 | 5000 | true |
| 0 - 10000 | 0 | true |
| 0 - 10000 | 10000 | true |
| 0 - 10000 | 10000.01 | false |
| 10000 - 100000 | 9999.99 | false |
| 10000 - 100000 | 10000 | true |
| -1000 - 0 | -500 | true |
| -1000 - 0 | 1 | false |

## Business Context

The Contains method is used by RateType to find the applicable tier for a balance:

```csharp
// In RateType.GetRate()
var tier = tiers.FirstOrDefault(t => t.Contains(amount));
return tier?.Rate ?? throw new InvalidOperationException(...);
```

---

*Last Updated: 2026-02-03*
