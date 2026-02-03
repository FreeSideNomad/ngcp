# US01: Money Arithmetic

> **Status**: Not Started
> **Parent Feature**: [F01: Money Type](f01-money-type.md)
> **Story Points**: 2

## User Story

**As a** domain developer
**I want** to perform arithmetic operations on Money values
**So that** I can calculate balances, interest, and fees correctly

## Description

Implement operator overloads for Money arithmetic: addition, subtraction, multiplication by scalar, division by scalar, and negation.

## Acceptance Criteria

### Addition (+)
- [ ] `Money(100) + Money(50)` returns `Money(150)`
- [ ] `Money(100.25) + Money(0.75)` returns `Money(101.00)`
- [ ] `Money.Zero + Money(100)` returns `Money(100)`

### Subtraction (-)
- [ ] `Money(100) - Money(30)` returns `Money(70)`
- [ ] `Money(30) - Money(100)` returns `Money(-70)`
- [ ] `Money(100) - Money.Zero` returns `Money(100)`

### Multiplication (*)
- [ ] `Money(100) * 0.05m` returns `Money(5)`
- [ ] `Money(100) * 2m` returns `Money(200)`
- [ ] `Money(100) * 0m` returns `Money.Zero`

### Division (/)
- [ ] `Money(100) / 4m` returns `Money(25)`
- [ ] `Money(100) / 3m` returns `Money(33.333...)`
- [ ] Division by zero throws `DivideByZeroException`

### Negation (unary -)
- [ ] `-Money(100)` returns `Money(-100)`
- [ ] `-Money(-100)` returns `Money(100)`
- [ ] `-Money.Zero` returns `Money.Zero`

## Implementation

```csharp
public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
public static Money operator -(Money a, Money b) => new(a.Amount - b.Amount);
public static Money operator *(Money a, decimal factor) => new(a.Amount * factor);
public static Money operator /(Money a, decimal divisor) => new(a.Amount / divisor);
public static Money operator -(Money a) => new(-a.Amount);
```

## Test Data

| Operation | Input | Expected |
|-----------|-------|----------|
| Addition | 1234.56 + 789.44 | 2024.00 |
| Subtraction | 1000.00 - 0.01 | 999.99 |
| Multiplication | 10000.00 * 0.035 | 350.00 |
| Division | 1000.00 / 365 | 2.739726... |
| Negation | -(500.00) | -500.00 |

## Notes

- All operations return new Money instances (immutability preserved)
- Precision is maintained through decimal arithmetic
- Rounding should be done explicitly via `Round()` method, not implicitly

---

*Last Updated: 2026-02-03*
