# US02: Schedule End Type

> **Status**: Not Started
> **Parent Feature**: [F04: Schedule Enums](f04-schedule-enums.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to specify how a schedule terminates
**So that** I can define open-ended or fixed-term schedules

## Description

Define the `ScheduleEndType` enumeration with options for no end, end date, or end after N repeats.

## Acceptance Criteria

### Enum Values
- [ ] `NoEnd` - Schedule continues indefinitely
- [ ] `EndDate` - Schedule ends on a specific date
- [ ] `EndRepeats` - Schedule ends after N occurrences

### Documentation
- [ ] Each value has XML documentation

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

/// <summary>
/// How a schedule terminates.
/// </summary>
public enum ScheduleEndType
{
    /// <summary>Schedule continues indefinitely.</summary>
    NoEnd,

    /// <summary>Schedule ends on a specific date.</summary>
    EndDate,

    /// <summary>Schedule ends after a specified number of occurrences.</summary>
    EndRepeats
}
```

## Usage Context

| End Type | Use Case | Example |
|----------|----------|---------|
| NoEnd | Daily interest accrual | Accrues until account closes |
| EndDate | Loan term | Payments until maturity date |
| EndRepeats | Fixed installments | 12 monthly payments |

## Schedule Configuration Example

```yaml
# NoEnd example
schedule_types:
  - name: accrual
    end_type: no_end

# EndDate example
schedule_types:
  - name: repayment
    end_type: end_date
    end_date_expression: "account.maturity_date"

# EndRepeats example
schedule_types:
  - name: fixed_payments
    end_type: end_repeats
    number_of_repeats_expression: "12"
```

---

*Last Updated: 2026-02-03*
