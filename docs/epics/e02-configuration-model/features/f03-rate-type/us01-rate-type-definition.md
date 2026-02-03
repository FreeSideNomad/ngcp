# US01: Rate Type Definition

> **Status**: Not Started
> **Parent Feature**: [F03: Rate Type](f03-rate-type.md)
> **Story Points**: 2

## User Story

**As a** product configurator
**I want** to define rate types with date-effective tiers
**So that** I can configure interest and fee structures

## Description

Implement the RateType class with Name, Label, and a dictionary of rate tiers keyed by effective date.

## Acceptance Criteria

### Construction
- [ ] RateType requires Name (string)
- [ ] RateType requires Label (string)
- [ ] RateTiers defaults to empty dictionary

### Rate Tiers Storage
- [ ] Tiers are keyed by date string (YYYY-MM-DD format)
- [ ] Each date key contains a list of RateTier
- [ ] Multiple effective dates can be configured

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed class RateType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>
    /// Rate tiers keyed by effective date (YYYY-MM-DD format).
    /// Each date key contains a list of tiers for that effective period.
    /// </summary>
    public Dictionary<string, List<RateTier>> RateTiers { get; init; } = new();
}
```

## YAML Example

```yaml
rate_types:
  interest:
    name: interest
    label: Interest Rate
    rate_tiers:
      "2024-01-01":
        - from_amount: 0
          to_amount: 10000
          rate: 0.03
        - from_amount: 10000
          to_amount: 100000
          rate: 0.035
        - from_amount: 100000
          to_amount: 999999999
          rate: 0.04
```

## Test Cases

```csharp
var rateType = new RateType
{
    Name = "interest",
    Label = "Interest Rate",
    RateTiers = new Dictionary<string, List<RateTier>>
    {
        ["2024-01-01"] = [
            new RateTier { FromAmount = 0, ToAmount = 10000, Rate = 0.03m },
            new RateTier { FromAmount = 10000, ToAmount = 100000, Rate = 0.035m }
        ]
    }
};

Assert.Equal("interest", rateType.Name);
Assert.Single(rateType.RateTiers);
Assert.Equal(2, rateType.RateTiers["2024-01-01"].Count);
```

---

*Last Updated: 2026-02-03*
