# US03: Business Day Adjustment

> **Status**: Not Started
> **Parent Feature**: [F04: Schedule Enums](f04-schedule-enums.md)
> **Story Points**: 1

## User Story

**As a** product configurator
**I want** to specify how non-business days are handled
**So that** transactions execute on valid business days

## Description

Define the `BusinessDayAdjustment` enumeration with options for handling schedules that fall on weekends or holidays.

## Acceptance Criteria

### Enum Values
- [ ] `NoAdjustment` - Execute on the scheduled date regardless
- [ ] `NextWorkingDay` - Move to next business day
- [ ] `PreviousWorkingDay` - Move to previous business day
- [ ] `ClosestWorkingDay` - Move to closest business day

### Documentation
- [ ] Each value has XML documentation

## Implementation

```csharp
namespace AccountServicing.Domain.Primitives;

/// <summary>
/// Business day adjustment rules.
/// </summary>
public enum BusinessDayAdjustment
{
    /// <summary>Execute on scheduled date regardless of business day status.</summary>
    NoAdjustment,

    /// <summary>Move to the next business day if scheduled date is not a business day.</summary>
    NextWorkingDay,

    /// <summary>Move to the previous business day if scheduled date is not a business day.</summary>
    PreviousWorkingDay,

    /// <summary>Move to the closest business day (next if equidistant).</summary>
    ClosestWorkingDay
}
```

## Adjustment Logic

### NextWorkingDay
```
If Saturday → Monday
If Sunday → Monday
If Monday Holiday → Tuesday
```

### PreviousWorkingDay
```
If Saturday → Friday
If Sunday → Friday
If Friday Holiday → Thursday
```

### ClosestWorkingDay
```
If Saturday → Friday (1 day back)
If Sunday → Monday (1 day forward)
If equidistant → Next
```

## Usage Context

| Product | Typical Adjustment | Reason |
|---------|-------------------|--------|
| Interest accrual | NoAdjustment | Accrues every day including weekends |
| Payment due | NextWorkingDay | Customers pay on business days |
| Month-end fees | PreviousWorkingDay | Must post in same month |
| Settlement | ClosestWorkingDay | Standard market practice |

---

*Last Updated: 2026-02-03*
