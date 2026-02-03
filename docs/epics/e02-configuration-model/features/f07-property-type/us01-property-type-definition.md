# US01: Property Type Definition

> **Status**: Not Started
> **Parent Feature**: [F07: Property Type](f07-property-type.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to define property types for accounts
**So that** accounts can have configurable attributes

## Description

Implement the PropertyType record with Name, Label, DataType, Required, and ValueDated flags.

## Acceptance Criteria

### Required Properties
- [ ] Name (string) - unique identifier
- [ ] Label (string) - display name
- [ ] DataType (DataType) - Decimal, String, or Boolean

### Optional Properties
- [ ] Required - whether property must be set (default true)
- [ ] ValueDated - whether property has time series values (default false)

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record PropertyType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Data type of the property value.</summary>
    public required DataType DataType { get; init; }

    /// <summary>Whether this property is required when creating an account.</summary>
    public bool Required { get; init; } = true;

    /// <summary>
    /// If true, property values are stored with effective dates (time series).
    /// Lookups return the value effective as of the query date.
    /// </summary>
    public bool ValueDated { get; init; } = false;
}
```

## YAML Examples

### Simple Property

```yaml
- name: monthlyFee
  label: Monthly Fee
  data_type: decimal
  required: true
```

### Value-Dated Property

```yaml
- name: withholdingTax
  label: Withholding Tax Rate
  data_type: decimal
  required: true
  value_dated: true
```

### Optional Property

```yaml
- name: accountNickname
  label: Account Nickname
  data_type: string
  required: false
```

## Test Cases

```csharp
// Required property
var monthlyFee = new PropertyType
{
    Name = "monthlyFee",
    Label = "Monthly Fee",
    DataType = DataType.Decimal
};
Assert.True(monthlyFee.Required);
Assert.False(monthlyFee.ValueDated);

// Value-dated property
var taxRate = new PropertyType
{
    Name = "withholdingTax",
    Label = "Withholding Tax Rate",
    DataType = DataType.Decimal,
    ValueDated = true
};
Assert.True(taxRate.ValueDated);
```

---

*Last Updated: 2026-02-03*
