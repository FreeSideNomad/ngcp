# US01: Banking Function Library

> **Status**: Not Started
> **Parent Feature**: [F03: Banking Functions](f03-banking-functions.md)
> **Story Points**: 3

## User Story

**As an** expression author
**I want** banking calculation functions
**So that** I can write correct financial expressions

## Acceptance Criteria

### SimpleInterest
- [ ] `SimpleInterest(10000, 0.05, 30, 365)` = 41.10 (approximately)
- [ ] Formula: principal × rate × days / daysInYear

### Round
- [ ] `Round(100.125)` = 100.12 (banker's rounding)
- [ ] `Round(100.135)` = 100.14 (banker's rounding)
- [ ] Uses MidpointRounding.ToEven

### Abs, Max, Min
- [ ] `Abs(-100)` = 100
- [ ] `Max(50, 100)` = 100
- [ ] `Min(50, 100)` = 50

### AmortizationPayment (PMT)
- [ ] `AmortizationPayment(100000, 0.06, 360)` ≈ 599.55
- [ ] Handles zero rate (returns principal/periods)

## Implementation

```csharp
public static class BankingFunctions
{
    public static decimal SimpleInterest(
        decimal principal, decimal rate, int days, int daysInYear = 365) =>
        principal * rate * days / daysInYear;

    public static decimal Round(decimal value, int decimals = 2) =>
        Math.Round(value, decimals, MidpointRounding.ToEven);

    public static decimal AmortizationPayment(
        decimal principal, decimal annualRate, int totalPeriods)
    {
        if (annualRate == 0) return principal / totalPeriods;
        var monthlyRate = annualRate / 12;
        var factor = (decimal)Math.Pow((double)(1 + monthlyRate), totalPeriods);
        return principal * (monthlyRate * factor) / (factor - 1);
    }
}
```

---

*Last Updated: 2026-02-03*
