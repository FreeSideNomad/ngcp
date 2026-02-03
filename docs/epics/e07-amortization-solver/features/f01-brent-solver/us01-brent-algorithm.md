# US01: Brent Algorithm

> **Status**: Not Started
> **Parent Feature**: [F01: Brent Solver](f01-brent-solver.md)
> **Story Points**: 5

## User Story

**As a** loan processor
**I want** to solve for payment amounts
**So that** loans amortize to zero at maturity

## Acceptance Criteria

### Solve Method
- [ ] Finds x where f(x) ≈ 0 within tolerance
- [ ] f(a) and f(b) must have opposite signs
- [ ] Returns decimal payment amount
- [ ] Converges in <100 iterations

### Algorithm Correctness
- [ ] Bisection fallback ensures progress
- [ ] Secant method accelerates convergence
- [ ] Inverse quadratic interpolation for smooth functions

### Integration with Valuation
- [ ] SolveInstalment uses BrentSolver
- [ ] Function evaluates forecast at payment level
- [ ] Returns principal balance at end date

## Test Cases

```csharp
var solver = new BrentSolver();

// Simple root finding: x^2 - 4 = 0, root at x=2
var root = solver.Solve(x => x * x - 4, 0, 10, 0.0001m);
Assert.Equal(2m, root, precision: 3);

// Loan payment solving
var valuation = CreateLoanValuation();
var payment = valuation.SolveInstalment();

// Verify zero principal
valuation.InitAccount();
valuation.Forecast(maturityDate, new());
Assert.True(Math.Abs(account.Positions["principal"].Amount.Amount) < 0.01m);
```

## Example: 5-Year Loan

```
Principal: $100,000
Rate: 6% annual
Term: 60 months

Solver finds: $1,933.28/month
After 60 payments: Principal ≈ $0.00
```

---

*Last Updated: 2026-02-03*
