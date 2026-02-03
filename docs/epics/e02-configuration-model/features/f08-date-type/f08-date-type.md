# F08: Date Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `DateTypeDefinition` configuration record that defines named date fields on an account. Examples include accrual start date, maturity date, and end date.

## Goals

1. Define named date fields for accounts
2. Specify required vs optional dates
3. Enable date references in expressions

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Date Type Definition](us01-date-type-definition.md) | Define date type record | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record DateTypeDefinition
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public bool Required { get; init; } = true;
}
```

## Business Context

### Common Date Types

| Name | Label | Product Type |
|------|-------|--------------|
| accrual_start | Accrual Start Date | All |
| maturity_date | Maturity Date | Fixed-term deposits |
| end_date | End Date | Loans |
| first_payment_date | First Payment Date | Loans |
| next_rate_reset | Next Rate Reset Date | Variable rate products |

## Acceptance Criteria

- [ ] DateTypeDefinition has name, label, required
- [ ] Required defaults to true
- [ ] Names are used in expression access (account.dates["name"])

---

*Last Updated: 2026-02-03*
