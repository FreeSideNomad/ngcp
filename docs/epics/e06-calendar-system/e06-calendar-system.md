# E06: Calendar System

> **Status**: Not Started
> **Priority**: P1
> **Dependencies**: [E01: Core Primitives](../e01-core-primitives/e01-core-primitives.md)
> **Epic Owner**: TBD

## Overview

Implement the calendar system for business day calculations, supporting holiday management and various adjustment rules.

## Goals

1. Determine if dates are business days
2. Adjust dates to nearest business day
3. Support multiple calendars (by region/currency)
4. Enable holiday configuration

## Features

| Feature | Description | Priority | Status |
|---------|-------------|----------|--------|
| [F01: Calendar](features/f01-calendar/f01-calendar.md) | Calendar with holidays and business day checks | P1 | Not Started |

## Technical Context

### Namespace

```
AccountServicing.Domain.Calendar
```

### Business Day Rules

- Weekends (Saturday, Sunday) are non-business days
- Holidays are non-business days
- Adjustments: Next, Previous, Closest

## Acceptance Criteria

- [ ] IsBusinessDay correctly identifies weekends
- [ ] IsBusinessDay correctly identifies holidays
- [ ] GetNextBusinessDay skips non-business days
- [ ] GetPreviousBusinessDay skips non-business days
- [ ] GetCalculatedBusinessDay applies adjustment rules

---

*Last Updated: 2026-02-03*
