# US01: Instalment Type Definition

> **Status**: Not Started
> **Parent Feature**: [F09: Instalment Type](f09-instalment-type.md)
> **Story Points**: 2

## User Story

**As a** product configurator
**I want** to define instalment configuration for loans
**So that** payment amounts can be calculated automatically

## Description

Implement the InstalmentType record with all properties for loan instalment configuration.

## Acceptance Criteria

### Required Properties
- [ ] Name (string) - unique identifier
- [ ] Label (string) - display name
- [ ] Timing (ScheduledTransactionTiming) - when payments process
- [ ] ScheduleName (string) - references payment schedule
- [ ] TransactionType (string) - references payment transaction
- [ ] PropertyName (string) - property storing payment amount
- [ ] SolveForZeroPosition (string) - position to zero out
- [ ] SolveForDate (string) - date field for target zero

## Implementation

```csharp
namespace AccountServicing.Domain.Configuration;

public sealed record InstalmentType
{
    /// <summary>Unique identifier.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>When instalments are processed (StartOfDay, EndOfDay).</summary>
    public required ScheduledTransactionTiming Timing { get; init; }

    /// <summary>Name of the schedule driving instalment dates.</summary>
    public required string ScheduleName { get; init; }

    /// <summary>Name of the transaction type for instalment payments.</summary>
    public required string TransactionType { get; init; }

    /// <summary>Name of the property storing the payment amount.</summary>
    public required string PropertyName { get; init; }

    /// <summary>Name of the position that should reach zero.</summary>
    public required string SolveForZeroPosition { get; init; }

    /// <summary>Name of the date field for the target zero date.</summary>
    public required string SolveForDate { get; init; }
}
```

## YAML Example

```yaml
instalment_type:
  name: payments
  label: Monthly Payments
  timing: start_of_day
  schedule_name: redemption
  transaction_type: redemption
  property_name: payment
  solve_for_zero_position: principal
  solve_for_date: end_date
```

## Test Cases

```csharp
var instalment = new InstalmentType
{
    Name = "payments",
    Label = "Monthly Payments",
    Timing = ScheduledTransactionTiming.StartOfDay,
    ScheduleName = "redemption",
    TransactionType = "redemption",
    PropertyName = "payment",
    SolveForZeroPosition = "principal",
    SolveForDate = "end_date"
};

Assert.Equal("payments", instalment.Name);
Assert.Equal("principal", instalment.SolveForZeroPosition);
Assert.Equal("end_date", instalment.SolveForDate);
```

## Solver Flow

```
1. Guess payment amount
      │
      ▼
2. Forecast account to end_date
      │
      ▼
3. Check principal balance
      │
      ├── > 0: Payment too low, increase
      ├── < 0: Payment too high, decrease
      └── = 0: Found solution!
      │
      ▼
4. Repeat until convergence
```

---

*Last Updated: 2026-02-03*
