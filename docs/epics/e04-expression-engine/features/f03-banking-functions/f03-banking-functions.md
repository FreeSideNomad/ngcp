# F03: Banking Functions

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E04: Expression Engine](../../e04-expression-engine.md)

## Overview

Implement static `BankingFunctions` class with financial calculation functions available in expressions.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Banking Function Library](us01-banking-function-library.md) | Implement banking calculation functions | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Expressions;

public static class BankingFunctions
{
    public static decimal SimpleInterest(decimal principal, decimal rate, int days, int daysInYear = 365);
    public static decimal CompoundInterest(decimal principal, decimal rate, int periods, int frequency);
    public static decimal Round(decimal value, int decimals = 2);
    public static decimal Abs(decimal value);
    public static decimal Max(decimal a, decimal b);
    public static decimal Min(decimal a, decimal b);
    public static decimal MinimumPayment(decimal balance, decimal minPercent, decimal minFloor);
    public static decimal AmortizationPayment(decimal principal, decimal annualRate, int totalPeriods);
}
```

## Acceptance Criteria

- [ ] SimpleInterest calculates P × R × D / Y
- [ ] Round uses banker's rounding
- [ ] AmortizationPayment implements PMT formula
- [ ] All functions are stateless/thread-safe
- [ ] Functions accessible in expressions

---

*Last Updated: 2026-02-03*
