# F04: Property Value

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E03: Runtime Model](../../e03-runtime-model.md)

## Overview

Implement the `PropertyValue<T>` generic class for storing time-series property values with date-based lookups.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: Value-Dated Lookup](us01-value-dated-lookup.md) | Get value effective as of date | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Runtime;

public sealed class PropertyValue<T>
{
    private readonly SortedDictionary<DateOnly, T> _values = new();

    public T this[DateOnly valueDate]
    {
        get => GetValueForDate(valueDate);
        set => _values[valueDate] = value;
    }

    public void Set(DateOnly effectiveDate, T value) => _values[effectiveDate] = value;
    public IReadOnlyDictionary<DateOnly, T> Values => _values;
}
```

## Acceptance Criteria

- [ ] Stores values with effective dates
- [ ] Lookup returns most recent value <= query date
- [ ] Indexer provides get/set access
- [ ] Throws if no value found for date

---

*Last Updated: 2026-02-03*
