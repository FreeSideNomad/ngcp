# F01: Brent Solver

> **Status**: Not Started
> **Priority**: P1
> **Parent Epic**: [E07: Amortization Solver](../../e07-amortization-solver.md)

## Overview

Implement Brent's method for root finding to solve for loan instalment amounts.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Brent Algorithm](us01-brent-algorithm.md) | Implement Brent's root-finding method | P1 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Amortization;

public interface IAmortizationSolver
{
    decimal Solve(Func<decimal, decimal> function, decimal a, decimal b, decimal tolerance);
}

public sealed class BrentSolver : IAmortizationSolver
{
    private const int MaxIterations = 100;

    public decimal Solve(Func<decimal, decimal> f, decimal a, decimal b, decimal tolerance)
    {
        // Brent's method combining bisection, secant, and inverse quadratic interpolation
    }
}
```

## Acceptance Criteria

- [ ] Finds root within tolerance
- [ ] Converges in reasonable iterations
- [ ] Throws if no root in interval
- [ ] Handles edge cases gracefully

---

*Last Updated: 2026-02-03*
