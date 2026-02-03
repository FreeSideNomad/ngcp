# E07: Amortization Solver

> **Status**: Not Started
> **Priority**: P1
> **Dependencies**: [E05: Account Valuation](../e05-account-valuation/e05-account-valuation.md)
> **Epic Owner**: TBD

## Overview

Implement the amortization solver using Brent's method to find instalment amounts that achieve zero target position at maturity.

## Goals

1. Implement Brent's root-finding algorithm
2. Integrate with AccountValuation for iterative solving
3. Find payment amounts that zero out principal

## Features

| Feature | Description | Priority | Status |
|---------|-------------|----------|--------|
| [F01: Brent Solver](features/f01-brent-solver/f01-brent-solver.md) | Brent's method implementation | P1 | Not Started |

## Technical Context

### Namespace

```
AccountServicing.Domain.Amortization
```

### Solving Process

1. Guess initial payment amount
2. Forecast account to maturity
3. Check target position balance
4. Adjust payment and repeat
5. Converge when balance ≈ 0

### Why Brent's Method?

- Combines bisection with interpolation
- Guaranteed convergence
- Faster than pure bisection
- No derivative required

## Acceptance Criteria

- [ ] Solver finds payment that zeros principal
- [ ] Converges within tolerance (0.01)
- [ ] Handles various loan terms and rates
- [ ] Reasonable iteration count (<100)

---

*Last Updated: 2026-02-03*
