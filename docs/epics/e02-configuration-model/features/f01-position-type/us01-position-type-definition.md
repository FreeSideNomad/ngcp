# US01: Position Type Definition

> **Status**: Not Started
> **Parent Feature**: [F01: Position Type](f01-position-type.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to define position types for an account type
**So that** accounts have the appropriate balance buckets

## Description

Implement the PositionType record with Name and Label properties.

## Acceptance Criteria

### Construction
- [ ] PositionType requires Name (string)
- [ ] PositionType requires Label (string)
- [ ] Properties are accessible after construction

### Immutability
- [ ] PositionType is a sealed record
- [ ] Properties have init-only setters

### Equality
- [ ] Two PositionTypes with same Name and Label are equal
- [ ] GetHashCode is consistent with equality

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record PositionType
{
    public required string Name { get; init; }
    public required string Label { get; init; }
}
```

## YAML Example

```yaml
position_types:
  - name: current
    label: Current Balance
  - name: accrued
    label: Interest Accrued
  - name: withholding
    label: Withholding Tax
```

## Test Cases

```csharp
// Construction
var positionType = new PositionType
{
    Name = "current",
    Label = "Current Balance"
};
Assert.Equal("current", positionType.Name);
Assert.Equal("Current Balance", positionType.Label);

// Equality
var pt1 = new PositionType { Name = "accrued", Label = "Accrued" };
var pt2 = new PositionType { Name = "accrued", Label = "Accrued" };
Assert.Equal(pt1, pt2);
```

---

*Last Updated: 2026-02-03*
