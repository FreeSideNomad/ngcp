# F01: Position Type

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E02: Configuration Model](../../e02-configuration-model.md)

## Overview

Implement the `PositionType` configuration type that defines a balance bucket within an account type. Position types represent different categories of balances such as current balance, accrued interest, or withholding tax.

## Goals

1. Define balance bucket categories for accounts
2. Provide human-readable labels for UI display
3. Enable position creation during account initialization

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Position Type Definition](us01-position-type-definition.md) | Define position type record | P0 | Not Started |

## Technical Design

### Type Definition

```csharp
namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a balance bucket within an account type.
/// Examples: "current", "accrued", "principal", "withholding"
/// </summary>
public sealed record PositionType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }
}
```

## Business Context

### Common Position Types

| Name | Label | Used In |
|------|-------|---------|
| current | Current Balance | Savings, Checking |
| accrued | Interest Accrued | All interest-bearing |
| principal | Principal | Loans |
| withholding | Withholding Tax | Savings (some jurisdictions) |
| interest_capitalized | Interest Capitalized | Loans |
| available | Available Balance | Credit products |

## Acceptance Criteria

- [ ] PositionType can be instantiated with name and label
- [ ] PositionType is immutable
- [ ] Two PositionTypes with same name and label are equal
- [ ] Name is used as dictionary key in Position collections

---

*Last Updated: 2026-02-03*
