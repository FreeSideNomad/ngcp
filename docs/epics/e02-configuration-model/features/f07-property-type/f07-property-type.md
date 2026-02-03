# F07: Property Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `PropertyType` configuration record that defines configurable properties on an account. Properties can be simple values or value-dated (time series).

## Goals

1. Define custom account properties
2. Support value-dated (time series) properties
3. Specify required vs optional properties
4. Define property data types

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Property Type Definition](us01-property-type-definition.md) | Define property type record | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record PropertyType
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public required DataType DataType { get; init; }
    public bool Required { get; init; } = true;
    public bool ValueDated { get; init; } = false;
}
```

## Business Context

### Property Examples

| Name | Type | ValueDated | Use Case |
|------|------|------------|----------|
| monthlyFee | Decimal | No | Fixed monthly fee |
| withholdingTax | Decimal | Yes | Tax rate changes over time |
| accountName | String | No | Customer-visible name |
| overdraftAllowed | Boolean | No | Feature flag |

### Value-Dated Properties

Properties marked `ValueDated = true`:
- Store values with effective dates
- Lookups return value effective as of query date
- Support rate changes mid-year

## Acceptance Criteria

- [ ] PropertyType has name, label, data type
- [ ] Required defaults to true
- [ ] ValueDated defaults to false
- [ ] DataType determines storage and validation

---

*Last Updated: 2026-02-03*
