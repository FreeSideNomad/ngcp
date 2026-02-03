# US01: Date Type Definition

> **Status**: Not Started
> **Parent Feature**: [F08: Date Type](f08-date-type.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to define date types for accounts
**So that** accounts have the appropriate date fields

## Description

Implement the DateTypeDefinition record with Name, Label, and Required properties.

## Acceptance Criteria

### Required Properties
- [ ] Name (string) - unique identifier
- [ ] Label (string) - display name

### Optional Properties
- [ ] Required - whether date must be set (default true)

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record DateTypeDefinition
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Whether this date is required when creating an account.</summary>
    public bool Required { get; init; } = true;
}
```

## YAML Examples

### Loan Date Types

```yaml
date_types:
  - name: accrual_start
    label: Accrual Start Date
    required: true
  - name: end_date
    label: Maturity Date
    required: true
  - name: first_payment_date
    label: First Payment Date
    required: false
```

## Test Cases

```csharp
var dateType = new DateTypeDefinition
{
    Name = "end_date",
    Label = "Maturity Date"
};

Assert.Equal("end_date", dateType.Name);
Assert.Equal("Maturity Date", dateType.Label);
Assert.True(dateType.Required);
```

## Usage in Expressions

Date types are accessed in expressions via the account:

```
account.end_date          // Direct access
account.GetDate("end_date")  // Method access
```

---

*Last Updated: 2026-02-03*
