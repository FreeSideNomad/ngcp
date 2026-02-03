# US01: Value-Dated Lookup

> **Status**: Not Started
> **Parent Feature**: [F04: Property Value](f04-property-value.md)
> **Story Points**: 2

## User Story

**As an** expression evaluator
**I want** to get property values as of a specific date
**So that** rate changes are applied correctly

## Acceptance Criteria

### Setting Values
- [ ] `property[date] = value` sets value for date
- [ ] `Set(date, value)` alternative method
- [ ] Later dates don't affect earlier lookups

### Getting Values
- [ ] `property[date]` returns value effective as of date
- [ ] Returns most recent value where effective <= query
- [ ] Throws if no value exists for query date

### Example Timeline
```
Dates:   Jan 1    Apr 1    Jul 1    Oct 1
Values:  15%      12%      10%      (none set)

Query Jun 15 → Returns 12% (Apr 1 value)
Query Aug 1  → Returns 10% (Jul 1 value)
Query Dec 31 → Returns 10% (Jul 1 value)
```

## Test Cases

```csharp
var taxRate = new PropertyValue<decimal>();
taxRate[new DateOnly(2024, 1, 1)] = 0.15m;
taxRate[new DateOnly(2024, 4, 1)] = 0.12m;
taxRate[new DateOnly(2024, 7, 1)] = 0.10m;

Assert.Equal(0.15m, taxRate[new DateOnly(2024, 2, 15)]);
Assert.Equal(0.12m, taxRate[new DateOnly(2024, 6, 15)]);
Assert.Equal(0.10m, taxRate[new DateOnly(2024, 12, 31)]);

Assert.Throws<InvalidOperationException>(() =>
    taxRate[new DateOnly(2023, 12, 31)]); // Before first value
```

---

*Last Updated: 2026-02-03*
