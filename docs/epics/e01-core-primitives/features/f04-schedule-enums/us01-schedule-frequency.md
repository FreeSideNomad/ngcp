# US01: Schedule Frequency

> **Status**: Not Started
> **Parent Feature**: [F04: Schedule Enums](f04-schedule-enums.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to specify how often a scheduled transaction recurs
**So that** I can define daily accruals and monthly events

## Description

Define the `ScheduleFrequency` enumeration with Daily and Monthly options.

## Acceptance Criteria

### Enum Values
- [ ] `Daily` - Schedule recurs every N days
- [ ] `Monthly` - Schedule recurs every N months

### Documentation
- [ ] Each value has XML documentation

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

/// <summary>
/// Schedule frequency for recurring transactions.
/// </summary>
public enum ScheduleFrequency
{
    /// <summary>Schedule recurs every N days.</summary>
    Daily,

    /// <summary>Schedule recurs every N months.</summary>
    Monthly
}
```

## Usage Context

| Frequency | Interval | Description |
|-----------|----------|-------------|
| Daily | 1 | Every day (interest accrual) |
| Daily | 7 | Weekly |
| Monthly | 1 | Every month (fees, payments) |
| Monthly | 3 | Quarterly |
| Monthly | 12 | Annually |

## Notes

- Interval is specified separately in ScheduleType
- Weekly could be `Daily` with interval 7
- Quarterly could be `Monthly` with interval 3
- No Weekly/Yearly enum values (handled by interval)

---

*Last Updated: 2026-02-03*
