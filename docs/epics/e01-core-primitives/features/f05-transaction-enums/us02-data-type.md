# US02: Data Type

> **Status**: Not Started
> **Parent Feature**: [F05: Transaction Enums](f05-transaction-enums.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to specify the data type for account properties
**So that** property values are validated and stored correctly

## Description

Define the `DataType` enumeration for specifying the type of configurable account properties.

## Acceptance Criteria

### Enum Values
- [ ] `Decimal` - Numeric values with decimal precision
- [ ] `String` - Text values
- [ ] `Boolean` - True/false flags

### Documentation
- [ ] Each value has XML documentation

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

/// <summary>
/// Data types for configurable properties.
/// </summary>
public enum DataType
{
    /// <summary>Numeric value with decimal precision.</summary>
    Decimal,

    /// <summary>Text value.</summary>
    String,

    /// <summary>Boolean (true/false) value.</summary>
    Boolean
}
```

## Usage in Property Types

```yaml
property_types:
  - name: monthlyFee
    label: Monthly Fee
    data_type: decimal
    required: true

  - name: accountName
    label: Account Name
    data_type: string
    required: false

  - name: overdraftAllowed
    label: Overdraft Allowed
    data_type: boolean
    required: true
```

## Mapping to C# Types

| DataType | C# Type | Default Value |
|----------|---------|---------------|
| Decimal | `decimal` | 0m |
| String | `string` | "" |
| Boolean | `bool` | false |

## Notes

- DataType is used for validation at account creation
- Expression engine works with actual C# types
- Serialization converts between YAML strings and typed values

---

*Last Updated: 2026-02-03*
