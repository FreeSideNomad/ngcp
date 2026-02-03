# F02: Rate Tier

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E01: Core Primitives](../../e01-core-primitives.md)

## Overview

Implement a `RateTier` value type representing a rate applicable within an amount range. Rate tiers enable tiered interest and fee structures where different rates apply to different balance brackets.

## Goals

1. Define rate applicability ranges (from/to amounts)
2. Support range containment checks for rate lookups
3. Enable tiered fee calculations across multiple brackets

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Rate Tier Definition](us01-rate-tier-definition.md) | Define rate tier with amount range and rate | P0 | Not Started |
| [US02: Range Containment](us02-range-containment.md) | Check if amount falls within tier range | P0 | Not Started |

## Technical Design

### Type Definition

```csharp
namespace AccountServicing.Domain.Primitives;

public sealed record RateTier
{
    public required decimal FromAmount { get; init; }
    public required decimal ToAmount { get; init; }
    public required decimal Rate { get; init; }

    public bool Contains(decimal amount) =>
        amount >= FromAmount && amount <= ToAmount;
}
```

### Design Decisions

1. **Sealed record**: Immutable value semantics with structural equality
2. **Required properties**: Ensures all tiers are fully specified
3. **Inclusive ranges**: Both FromAmount and ToAmount are inclusive
4. **Decimal rate**: Rate expressed as decimal (e.g., 0.035 = 3.5%)

## Business Context

Tiered rates are used for:
- **Interest rates**: Higher balances may earn higher rates
- **Fee structures**: Volume-based fees with decreasing marginal rates
- **Pricing tiers**: Different pricing for different usage levels

### Example: Savings Interest Tiers

| From | To | Rate |
|------|-----|------|
| 0 | 10,000 | 3.0% |
| 10,000 | 100,000 | 3.5% |
| 100,000 | ∞ | 4.0% |

## Acceptance Criteria

- [ ] RateTier can be instantiated with from, to, and rate
- [ ] Two RateTiers with same values are equal
- [ ] Contains returns true for amounts in range
- [ ] Contains returns false for amounts outside range
- [ ] Boundary values (FromAmount, ToAmount) are inclusive

---

*Last Updated: 2026-02-03*
