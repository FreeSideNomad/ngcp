# US01: Business Day Checks

> **Status**: Not Started
> **Parent Feature**: [F01: Calendar](f01-calendar.md)
> **Story Points**: 3

## User Story

**As a** scheduling engine
**I want** to check and adjust for business days
**So that** transactions process on valid banking days

## Acceptance Criteria

### IsBusinessDay
- [ ] Returns false for Saturday
- [ ] Returns false for Sunday
- [ ] Returns false for configured holidays
- [ ] Returns true otherwise

### GetNextBusinessDay
- [ ] Friday → Friday (if business day)
- [ ] Saturday → Monday
- [ ] Sunday → Monday
- [ ] Holiday → Next non-holiday weekday

### GetPreviousBusinessDay
- [ ] Monday → Monday (if business day)
- [ ] Saturday → Friday
- [ ] Sunday → Friday
- [ ] Holiday → Previous non-holiday weekday

### GetCalculatedBusinessDay
- [ ] AnyDay → returns input date unchanged
- [ ] NextWorkingDay → GetNextBusinessDay
- [ ] PreviousWorkingDay → GetPreviousBusinessDay
- [ ] ClosestWorkingDay → whichever is fewer days away

## Test Cases

```csharp
var calendar = new Calendar { Name = "US" };
calendar.Add("New Years", new DateOnly(2024, 1, 1)); // Monday

// Weekend checks
Assert.False(calendar.IsBusinessDay(new DateOnly(2024, 1, 6))); // Saturday
Assert.False(calendar.IsBusinessDay(new DateOnly(2024, 1, 7))); // Sunday
Assert.True(calendar.IsBusinessDay(new DateOnly(2024, 1, 8)));  // Monday

// Holiday check
Assert.False(calendar.IsBusinessDay(new DateOnly(2024, 1, 1))); // Holiday

// Next business day
Assert.Equal(
    new DateOnly(2024, 1, 2),
    calendar.GetNextBusinessDay(new DateOnly(2024, 1, 1)));
```

---

*Last Updated: 2026-02-03*
