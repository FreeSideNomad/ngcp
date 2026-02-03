# US04: Money Conversions

> **Status**: Not Started
> **Parent Feature**: [F01: Money Type](f01-money-type.md)
> **Story Points**: 1

## User Story

**As a** domain developer
**I want** to convert between Money and decimal types
**So that** I can integrate with external systems and perform calculations

## Description

Implement conversion operators between Money and decimal. Use explicit conversion from decimal (to make intentional) and implicit conversion to decimal (for calculations).

## Acceptance Criteria

### Implicit Conversion to Decimal
- [ ] `decimal d = new Money(100.50m)` compiles and returns `100.50m`
- [ ] Money can be used directly in decimal expressions
- [ ] Expression `Money(100) + 50m` compiles (Money implicitly converts)

### Explicit Conversion from Decimal
- [ ] `Money m = (Money)100.50m` compiles and creates `Money(100.50)`
- [ ] `new Money(d)` constructor works for any decimal

### ToString Formatting
- [ ] `Money(100).ToString()` returns `"100.00"`
- [ ] `Money(1234.567).ToString()` returns `"1234.57"` (2 decimal places)
- [ ] `Money(-50.5).ToString()` returns `"-50.50"`
- [ ] `Money(0).ToString()` returns `"0.00"`

## Implementation

```csharp
public static implicit operator decimal(Money m) => m.Amount;
public static explicit operator Money(decimal d) => new(d);

public override string ToString() => Amount.ToString("F2");
```

## Design Rationale

### Why Implicit to Decimal?
- Money frequently participates in mathematical expressions
- Expression engine (Flee) works with decimal types
- Reduces ceremony when value extraction is needed

### Why Explicit from Decimal?
- Creating Money should be an intentional act
- Prevents accidental wrapping of non-monetary values
- Makes code more self-documenting

## Test Data

| Conversion | Input | Expected |
|------------|-------|----------|
| To decimal | Money(1234.56) | 1234.56m |
| From decimal | (Money)99.99m | Money(99.99) |
| ToString | Money(10000) | "10000.00" |
| ToString | Money(-0.01) | "-0.01" |

## Integration Context

Conversions are used when:
- Evaluating expressions that return decimal
- Serializing to JSON/YAML
- Displaying to users
- Passing to external calculations (solver)

---

*Last Updated: 2026-02-03*
