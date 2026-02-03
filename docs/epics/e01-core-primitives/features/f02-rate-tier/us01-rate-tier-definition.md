# US01: Rate Tier Definition

> **Status**: Not Started
> **Parent Feature**: [F02: Rate Tier](f02-rate-tier.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to define rate tiers with amount ranges and applicable rates
**So that** I can configure tiered interest and fee structures

## Description

Implement the RateTier record with required properties for amount range boundaries and the applicable rate.

## Acceptance Criteria

### Construction
- [ ] RateTier requires FromAmount, ToAmount, and Rate
- [ ] All properties are accessible after construction
- [ ] RateTier is immutable after construction

### Equality
- [ ] Two RateTiers with same FromAmount, ToAmount, Rate are equal
- [ ] Two RateTiers with different values are not equal
- [ ] GetHashCode returns same value for equal RateTiers

### Validation (implicit)
- [ ] ToAmount should logically be >= FromAmount (not enforced at type level)
- [ ] Rate can be negative (for debit interest scenarios)

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

public sealed record RateTier
{
    public required decimal FromAmount { get; init; }
    public required decimal ToAmount { get; init; }
    public required decimal Rate { get; init; }
}
```

## Test Data

| FromAmount | ToAmount | Rate | Description |
|------------|----------|------|-------------|
| 0 | 10000 | 0.03 | Low balance tier |
| 10000 | 100000 | 0.035 | Medium balance tier |
| 100000 | 999999999 | 0.04 | High balance tier |
| 0 | 1000 | 0.001 | Fee rate tier |

## Notes

- Rate is stored as decimal fraction (0.035 = 3.5%)
- Large ToAmount values (999999999) represent "unlimited" upper bounds
- Validation of tier ordering/overlap is done at RateType level

---

*Last Updated: 2026-02-03*
