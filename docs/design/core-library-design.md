# NGCP.Core Library Design

> **Status**: DRAFT
> **Date**: 2026-02-03
> **Reference**: [igormusic/transaction-accounts](https://github.com/igormusic/transaction-accounts)

## 1. Introduction

### 1.1 Purpose

This document defines the design for `NGCP.Core`, a standalone C# library implementing configuration-driven financial account processing. The library provides the domain model and calculation engine equivalent to the Python `transaction-accounts` library, adapted for the .NET ecosystem.

### 1.2 Scope

**In Scope:**
- Value objects (Money, Rates, DateRange, etc.)
- Configuration model (AccountType, PositionType, TransactionType, etc.)
- Runtime model (Account, Position, Transaction, Entry)
- Expression engine integration (Flee)
- Account valuation and forecasting
- Business day calendar calculations
- Amortization/instalment solver

**Out of Scope:**
- Persistence (Marten/PostgreSQL) - handled by `NGCP.Infrastructure`
- Event sourcing (Wolverine) - handled by `NGCP.Application`
- API/UI layers - handled by `NGCP.Web`

### 1.3 Design Principles

1. **Configuration-Driven**: Products defined in YAML/JSON, not compiled code
2. **Expression-Based**: Business rules as Flee expressions for runtime flexibility
3. **Immutable Ledger**: Entries never modified, only appended
4. **Single-Currency Accounts**: Currency at Account level, not per-transaction
5. **Knowledge/Operational Separation**: Clear boundary between configuration (knowledge) and runtime (operational) layers

---

## 2. Package Structure

```
NGCP.Core/
├── NGCP.Core.csproj
├── Primitives/
│   ├── Money.cs
│   ├── InterestRate.cs
│   ├── RateTier.cs
│   ├── DateRange.cs
│   ├── DayCountConvention.cs
│   └── ScheduleFrequency.cs
├── Configuration/
│   ├── AccountType.cs
│   ├── PositionType.cs
│   ├── TransactionType.cs
│   ├── PositionRule.cs
│   ├── RateType.cs
│   ├── ScheduleType.cs
│   ├── ScheduledTransaction.cs
│   ├── TriggeredTransaction.cs
│   ├── PropertyType.cs
│   ├── DateTypeDefinition.cs
│   └── InstalmentType.cs
├── Runtime/
│   ├── Account.cs
│   ├── Position.cs
│   ├── Transaction.cs
│   ├── Schedule.cs
│   ├── PropertyValue.cs
│   ├── Instalment.cs
│   └── ExternalTransaction.cs
├── Expressions/
│   ├── IExpressionEngine.cs
│   ├── FleeExpressionEngine.cs
│   ├── ExpressionContext.cs
│   └── BankingFunctions.cs
├── Valuation/
│   ├── AccountValuation.cs
│   ├── TransactionTrace.cs
│   └── TransactionDifference.cs
├── Calendar/
│   ├── Calendar.cs
│   ├── HolidayDate.cs
│   └── BusinessDayCalculation.cs
├── Amortization/
│   ├── IAmortizationSolver.cs
│   └── BrentSolver.cs
└── Serialization/
    ├── AccountTypeSerializer.cs
    └── YamlConfigurationLoader.cs
```

### 2.1 Package Dependencies

```mermaid
graph TD
    Primitives --> |none|
    Configuration --> Primitives
    Runtime --> Configuration
    Runtime --> Primitives
    Expressions --> Runtime
    Valuation --> Runtime
    Valuation --> Expressions
    Calendar --> Primitives
    Amortization --> Valuation
    Serialization --> Configuration
```

---

## 3. Primitives

### 3.1 Money

A value type representing monetary amounts without currency (currency is at Account level).

```csharp
namespace NGCP.Core.Primitives;

/// <summary>
/// Represents a monetary amount. Currency is determined by the containing Account.
/// Uses decimal for financial precision.
/// </summary>
public readonly record struct Money : IComparable<Money>
{
    public decimal Amount { get; }

    public Money(decimal amount) => Amount = amount;

    public static Money Zero => new(0m);

    public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
    public static Money operator -(Money a, Money b) => new(a.Amount - b.Amount);
    public static Money operator *(Money a, decimal factor) => new(a.Amount * factor);
    public static Money operator /(Money a, decimal divisor) => new(a.Amount / divisor);
    public static Money operator -(Money a) => new(-a.Amount);

    public static bool operator >(Money a, Money b) => a.Amount > b.Amount;
    public static bool operator <(Money a, Money b) => a.Amount < b.Amount;
    public static bool operator >=(Money a, Money b) => a.Amount >= b.Amount;
    public static bool operator <=(Money a, Money b) => a.Amount <= b.Amount;

    public int CompareTo(Money other) => Amount.CompareTo(other.Amount);

    public Money Round(int decimals = 2) =>
        new(Math.Round(Amount, decimals, MidpointRounding.ToEven));

    public Money Abs() => new(Math.Abs(Amount));

    public override string ToString() => Amount.ToString("F2");

    public static implicit operator decimal(Money m) => m.Amount;
    public static explicit operator Money(decimal d) => new(d);
}
```

### 3.2 RateTier

```csharp
namespace NGCP.Core.Primitives;

/// <summary>
/// Represents a rate tier with amount range and applicable rate.
/// Used for tiered interest rates and fee structures.
/// </summary>
public sealed record RateTier
{
    public required decimal FromAmount { get; init; }
    public required decimal ToAmount { get; init; }
    public required decimal Rate { get; init; }

    /// <summary>
    /// Returns true if the specified amount falls within this tier's range.
    /// </summary>
    public bool Contains(decimal amount) =>
        amount >= FromAmount && amount <= ToAmount;
}
```

### 3.3 DayCountConvention

```csharp
namespace NGCP.Core.Primitives;

/// <summary>
/// Day count conventions for interest calculations.
/// </summary>
public enum DayCountConvention
{
    /// <summary>Actual days / 365</summary>
    Actual365,

    /// <summary>Actual days / 360</summary>
    Actual360,

    /// <summary>30 days per month / 360</summary>
    Thirty360,

    /// <summary>Actual days / actual days in year (365 or 366)</summary>
    ActualActual
}

public static class DayCountConventionExtensions
{
    public static int GetDivisor(this DayCountConvention convention, DateOnly date) =>
        convention switch
        {
            DayCountConvention.Actual365 => 365,
            DayCountConvention.Actual360 => 360,
            DayCountConvention.Thirty360 => 360,
            DayCountConvention.ActualActual => DateTime.IsLeapYear(date.Year) ? 366 : 365,
            _ => throw new ArgumentOutOfRangeException(nameof(convention))
        };
}
```

### 3.4 ScheduleFrequency and Related Enums

```csharp
namespace NGCP.Core.Primitives;

/// <summary>
/// Schedule frequency for recurring transactions.
/// </summary>
public enum ScheduleFrequency
{
    Daily,
    Monthly
}

/// <summary>
/// How a schedule terminates.
/// </summary>
public enum ScheduleEndType
{
    NoEnd,
    EndDate,
    EndRepeats
}

/// <summary>
/// Business day adjustment rules.
/// </summary>
public enum BusinessDayAdjustment
{
    NoAdjustment,
    NextWorkingDay,
    PreviousWorkingDay,
    ClosestWorkingDay
}

/// <summary>
/// When during the day a scheduled transaction executes.
/// </summary>
public enum ScheduledTransactionTiming
{
    StartOfDay,
    EndOfDay
}

/// <summary>
/// Operations that can be applied to positions.
/// </summary>
public enum TransactionOperation
{
    Credit,
    Debit,
    Set
}

/// <summary>
/// Data types for configurable properties.
/// </summary>
public enum DataType
{
    Decimal,
    String,
    Boolean
}
```

---

## 4. Configuration Model (Knowledge Level)

The configuration model defines product behavior. These classes are deserialized from YAML/JSON and remain immutable during account processing.

### 4.1 PositionType

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines a balance bucket within an account type.
/// Examples: "current", "accrued", "principal", "withholding"
/// </summary>
public sealed record PositionType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }
}
```

### 4.2 PositionRule

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines how a transaction type affects a position.
/// </summary>
public sealed record PositionRule
{
    /// <summary>The operation to apply (Credit, Debit, Set).</summary>
    public required TransactionOperation Operation { get; init; }

    /// <summary>Name of the position type to affect.</summary>
    public required string PositionTypeName { get; init; }
}
```

### 4.3 TransactionType

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines a type of transaction that can be posted to an account.
/// Each transaction type specifies which positions it affects and how.
/// </summary>
public sealed record TransactionType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Rules defining how this transaction affects positions.</summary>
    public IReadOnlyList<PositionRule> PositionRules { get; init; } = [];

    /// <summary>
    /// If true, amounts are not rounded during processing.
    /// Used for accrual calculations that accumulate small amounts.
    /// </summary>
    public bool MaximumPrecision { get; init; } = false;
}
```

### 4.4 RateType

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines a rate structure with date-effective tiered rates.
/// Supports lookups by date and amount for tiered interest/fee calculations.
/// </summary>
public sealed class RateType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>
    /// Rate tiers keyed by effective date (YYYY-MM-DD format).
    /// Each date key contains a list of tiers for that effective period.
    /// </summary>
    public Dictionary<string, List<RateTier>> RateTiers { get; init; } = new();

    /// <summary>
    /// Gets the applicable rate for a given date and amount.
    /// Finds the most recent effective date and matching tier.
    /// </summary>
    public decimal GetRate(DateOnly valueDate, decimal amount)
    {
        var tiers = GetTiersForDate(valueDate);
        var tier = tiers.FirstOrDefault(t => t.Contains(amount));

        if (tier is null)
        {
            if (amount < 0) return 0m;
            throw new InvalidOperationException(
                $"No rate tier found for amount {amount} on {valueDate} in rate type '{Name}'");
        }

        return tier.Rate;
    }

    /// <summary>
    /// Calculates a tiered fee across multiple brackets.
    /// Used for volume-based fee calculations.
    /// </summary>
    public decimal GetFee(DateOnly valueDate, decimal fromAmount, decimal toAmount)
    {
        var tiers = GetTiersForDate(valueDate);
        var processed = fromAmount;
        var fee = 0m;

        foreach (var tier in tiers.OrderBy(t => t.FromAmount))
        {
            if (tier.FromAmount > toAmount) break;
            if (tier.ToAmount <= processed) continue;

            var start = Math.Max(tier.FromAmount, processed);
            var end = Math.Min(tier.ToAmount, toAmount);
            var portion = end - start;

            fee += portion * tier.Rate;
            processed = end;

            if (processed >= toAmount) break;
        }

        return fee;
    }

    /// <summary>
    /// Calculates daily fee by dividing monthly fee by days in month.
    /// </summary>
    public decimal GetDailyFee(decimal users, DateOnly valueDate)
    {
        var daysInMonth = DateTime.DaysInMonth(valueDate.Year, valueDate.Month);
        var monthlyFee = GetFee(valueDate, 0m, users);
        return monthlyFee / daysInMonth;
    }

    private IReadOnlyList<RateTier> GetTiersForDate(DateOnly valueDate)
    {
        var dateKey = valueDate.ToString("yyyy-MM-dd");
        var applicableDates = RateTiers.Keys
            .Where(d => string.Compare(d, dateKey, StringComparison.Ordinal) <= 0)
            .ToList();

        if (applicableDates.Count == 0)
            throw new InvalidOperationException(
                $"No rate tiers found for date {valueDate} in rate type '{Name}'");

        var effectiveDate = applicableDates.Max()!;
        return RateTiers[effectiveDate];
    }
}
```

### 4.5 ScheduleType

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines a recurring schedule pattern for automated transactions.
/// </summary>
public sealed record ScheduleType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Frequency of recurrence (Daily, Monthly).</summary>
    public required ScheduleFrequency Frequency { get; init; }

    /// <summary>How the schedule terminates.</summary>
    public required ScheduleEndType EndType { get; init; }

    /// <summary>Business day adjustment rule.</summary>
    public required BusinessDayAdjustment BusinessDayAdjustment { get; init; }

    /// <summary>Expression evaluating to interval between occurrences.</summary>
    public required string IntervalExpression { get; init; }

    /// <summary>Expression evaluating to schedule start date.</summary>
    public required string StartDateExpression { get; init; }

    /// <summary>Expression evaluating to schedule end date (if EndType is EndDate).</summary>
    public string? EndDateExpression { get; init; }

    /// <summary>Expression evaluating to number of repeats (if EndType is EndRepeats).</summary>
    public string? NumberOfRepeatsExpression { get; init; }

    /// <summary>Expression evaluating to dates to include regardless of schedule.</summary>
    public string? IncludeDatesExpression { get; init; }

    /// <summary>Expression evaluating to dates to exclude from schedule.</summary>
    public string? ExcludeDatesExpression { get; init; }

    /// <summary>Whether the schedule can be modified at runtime.</summary>
    public bool Editable { get; init; } = true;
}
```

### 4.6 ScheduledTransaction

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Binds a schedule to a transaction type with an amount expression.
/// When the schedule is due, this transaction is automatically generated.
/// </summary>
public sealed record ScheduledTransaction
{
    /// <summary>Name of the schedule that triggers this transaction.</summary>
    public required string ScheduleName { get; init; }

    /// <summary>When during the day this executes (StartOfDay, EndOfDay).</summary>
    public required ScheduledTransactionTiming Timing { get; init; }

    /// <summary>Name of the transaction type to generate.</summary>
    public required string GeneratedTransactionType { get; init; }

    /// <summary>Expression evaluating to the transaction amount.</summary>
    public required string AmountExpression { get; init; }
}
```

### 4.7 TriggeredTransaction

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines a cascade transaction that fires when a trigger transaction is posted.
/// Example: Withholding tax triggered by interest capitalization.
/// </summary>
public sealed record TriggeredTransaction
{
    /// <summary>Name of the transaction type that triggers this.</summary>
    public required string TriggerTransactionTypeName { get; init; }

    /// <summary>Name of the transaction type to generate.</summary>
    public required string GeneratedTransactionType { get; init; }

    /// <summary>
    /// Expression evaluating to the transaction amount.
    /// Has access to 'transaction' (the trigger), 'account', 'accountType', 'value_date'.
    /// </summary>
    public required string AmountExpression { get; init; }
}
```

### 4.8 PropertyType

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines a configurable property on an account.
/// Properties can be simple values or value-dated (time series).
/// </summary>
public sealed record PropertyType
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Data type of the property value.</summary>
    public required DataType DataType { get; init; }

    /// <summary>Whether this property is required when creating an account.</summary>
    public bool Required { get; init; } = true;

    /// <summary>
    /// If true, property values are stored with effective dates (time series).
    /// Lookups return the value effective as of the query date.
    /// </summary>
    public bool ValueDated { get; init; } = false;
}
```

### 4.9 DateTypeDefinition

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines a named date field on an account.
/// Examples: "accrual_start", "end_date", "maturity_date"
/// </summary>
public sealed record DateTypeDefinition
{
    /// <summary>Unique identifier within the account type.</summary>
    public required string Name { get; init; }

    /// <summary>Display label for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Whether this date is required when creating an account.</summary>
    public bool Required { get; init; } = true;
}
```

### 4.10 InstalmentType

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Defines instalment/amortization configuration for loan products.
/// Supports solving for payment amounts that achieve zero balance.
/// </summary>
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

### 4.11 AccountType

```csharp
namespace NGCP.Core.Configuration;

/// <summary>
/// Master product definition containing all configuration for an account type.
/// This is the root of the knowledge-level model.
/// </summary>
public sealed class AccountType
{
    /// <summary>Unique product code.</summary>
    public required string Name { get; init; }

    /// <summary>Display name for UI.</summary>
    public required string Label { get; init; }

    /// <summary>Position types (balance buckets).</summary>
    public IReadOnlyList<PositionType> PositionTypes { get; init; } = [];

    /// <summary>Transaction types.</summary>
    public IReadOnlyList<TransactionType> TransactionTypes { get; init; } = [];

    /// <summary>Named date fields.</summary>
    public IReadOnlyList<DateTypeDefinition> DateTypes { get; init; } = [];

    /// <summary>Rate types keyed by name.</summary>
    public IReadOnlyDictionary<string, RateType> RateTypes { get; init; } =
        new Dictionary<string, RateType>();

    /// <summary>Schedule types.</summary>
    public IReadOnlyList<ScheduleType> ScheduleTypes { get; init; } = [];

    /// <summary>Scheduled transactions.</summary>
    public IReadOnlyList<ScheduledTransaction> ScheduledTransactions { get; init; } = [];

    /// <summary>Triggered transactions.</summary>
    public IReadOnlyList<TriggeredTransaction> TriggeredTransactions { get; init; } = [];

    /// <summary>Property types.</summary>
    public IReadOnlyList<PropertyType> PropertyTypes { get; init; } = [];

    /// <summary>Instalment configuration (for loan products).</summary>
    public InstalmentType? InstalmentType { get; init; }

    /// <summary>Gets a transaction type by name.</summary>
    public TransactionType GetTransactionType(string name) =>
        TransactionTypes.FirstOrDefault(t => t.Name == name)
        ?? throw new InvalidOperationException($"Transaction type '{name}' not found");

    /// <summary>Gets a rate type by name.</summary>
    public RateType GetRateType(string name) =>
        RateTypes.TryGetValue(name, out var rate)
            ? rate
            : throw new InvalidOperationException($"Rate type '{name}' not found");

    /// <summary>Gets a triggered transaction for the specified trigger type.</summary>
    public TriggeredTransaction? GetTriggeredTransaction(string triggerTypeName) =>
        TriggeredTransactions.FirstOrDefault(t => t.TriggerTransactionTypeName == triggerTypeName);

    /// <summary>Gets a schedule type by name.</summary>
    public ScheduleType GetScheduleType(string name) =>
        ScheduleTypes.FirstOrDefault(s => s.Name == name)
        ?? throw new InvalidOperationException($"Schedule type '{name}' not found");
}
```

---

## 5. Runtime Model (Operational Level)

The runtime model represents account instances and their state during processing.

### 5.1 Position

```csharp
namespace NGCP.Core.Runtime;

/// <summary>
/// Represents a balance bucket within an account at runtime.
/// </summary>
public sealed class Position
{
    /// <summary>Current balance amount.</summary>
    public Money Amount { get; private set; } = Money.Zero;

    /// <summary>Applies an operation to this position.</summary>
    public void ApplyOperation(TransactionOperation operation, Money amount)
    {
        Amount = operation switch
        {
            TransactionOperation.Credit => Amount + amount,
            TransactionOperation.Debit => Amount - amount,
            TransactionOperation.Set => amount,
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };
    }

    /// <summary>Creates a copy of this position.</summary>
    public Position Copy() => new() { Amount = Amount };

    /// <summary>Resets the position to zero.</summary>
    public void Reset() => Amount = Money.Zero;
}
```

### 5.2 Transaction

```csharp
namespace NGCP.Core.Runtime;

/// <summary>
/// Represents a posted transaction in the account ledger.
/// Transactions are immutable once created.
/// </summary>
public sealed record Transaction
{
    /// <summary>Date the transaction was initiated.</summary>
    public required DateOnly ActionDate { get; init; }

    /// <summary>Date the transaction takes effect for accounting.</summary>
    public required DateOnly ValueDate { get; init; }

    /// <summary>Name of the transaction type.</summary>
    public required string TransactionType { get; init; }

    /// <summary>Transaction amount.</summary>
    public required Money Amount { get; init; }

    /// <summary>True if generated by the system (scheduled/triggered).</summary>
    public required bool SystemGenerated { get; init; }

    /// <summary>Converts to an external transaction for re-processing.</summary>
    public ExternalTransaction ToExternalTransaction() => new()
    {
        TransactionTypeName = TransactionType,
        Amount = Amount,
        ValueDate = ValueDate
    };
}
```

### 5.3 ExternalTransaction

```csharp
namespace NGCP.Core.Runtime;

/// <summary>
/// Represents a transaction from an external source to be processed.
/// </summary>
public sealed record ExternalTransaction
{
    public required string TransactionTypeName { get; init; }
    public required Money Amount { get; init; }
    public required DateOnly ValueDate { get; init; }
}
```

### 5.4 Schedule

```csharp
namespace NGCP.Core.Runtime;

/// <summary>
/// Runtime schedule instance with calculated dates.
/// </summary>
public sealed class Schedule
{
    public required DateOnly StartDate { get; init; }
    public required ScheduleEndType EndType { get; init; }
    public required ScheduleFrequency Frequency { get; init; }
    public required int Interval { get; init; }
    public required BusinessDayAdjustment Adjustment { get; init; }
    public DateOnly? EndDate { get; init; }
    public int NumberOfRepeats { get; init; }
    public IReadOnlyList<DateOnly> IncludeDates { get; init; } = [];
    public IReadOnlyList<DateOnly> ExcludeDates { get; init; } = [];

    private HashSet<DateOnly>? _cachedDates;

    /// <summary>
    /// Determines if the schedule is due on the specified date.
    /// </summary>
    public bool IsDue(DateOnly testDate)
    {
        // Optimization for simple daily schedules
        if (IsSimpleDailySchedule())
        {
            return EndType switch
            {
                ScheduleEndType.NoEnd => testDate >= StartDate,
                ScheduleEndType.EndDate => testDate >= StartDate && testDate <= EndDate,
                _ => GetAllDates(testDate.AddYears(50)).Contains(testDate)
            };
        }

        _cachedDates ??= GetAllDates(StartDate.AddYears(50)).ToHashSet();
        return _cachedDates.Contains(testDate);
    }

    /// <summary>
    /// Gets all scheduled dates up to the specified date.
    /// </summary>
    public IReadOnlyList<DateOnly> GetAllDates(DateOnly toDate)
    {
        var dates = new List<DateOnly>();
        var repeats = 1;
        var iterator = StartDate;
        var adjustedDate = GetAdjusted(iterator);

        while (!IsCompleted(repeats, adjustedDate, toDate))
        {
            dates.Add(adjustedDate);
            iterator = GetNext(repeats);
            adjustedDate = GetAdjusted(iterator);
            repeats++;
        }

        // Add include dates not already in list
        foreach (var includeDate in IncludeDates)
        {
            if (!dates.Contains(includeDate))
                dates.Add(includeDate);
        }

        // Remove exclude dates
        dates.RemoveAll(d => ExcludeDates.Contains(d));

        return dates.OrderBy(d => d).ToList();
    }

    private bool IsSimpleDailySchedule() =>
        Frequency == ScheduleFrequency.Daily &&
        Interval == 1 &&
        Adjustment == BusinessDayAdjustment.NoAdjustment;

    private DateOnly GetNext(int repeats) =>
        Frequency switch
        {
            ScheduleFrequency.Daily => StartDate.AddDays(Interval * repeats),
            ScheduleFrequency.Monthly => StartDate.AddMonths(Interval * repeats),
            _ => throw new InvalidOperationException($"Unknown frequency: {Frequency}")
        };

    private bool IsCompleted(int repeats, DateOnly testDate, DateOnly lastDate)
    {
        if (testDate > lastDate) return true;
        if (EndType == ScheduleEndType.EndDate && EndDate.HasValue && testDate > EndDate.Value) return true;
        if (EndType == ScheduleEndType.NoEnd) return false;
        return EndType == ScheduleEndType.EndRepeats && repeats > NumberOfRepeats;
    }

    private DateOnly GetAdjusted(DateOnly date)
    {
        // TODO: Integrate with Calendar for business day adjustments
        return date;
    }
}
```

### 5.5 PropertyValue

```csharp
namespace NGCP.Core.Runtime;

/// <summary>
/// Stores time-series property values with date-based lookups.
/// Returns the value effective as of the query date.
/// </summary>
public sealed class PropertyValue<T>
{
    private readonly SortedDictionary<DateOnly, T> _values = new();

    public T this[DateOnly valueDate]
    {
        get
        {
            var applicableDate = _values.Keys
                .Where(d => d <= valueDate)
                .OrderByDescending(d => d)
                .FirstOrDefault();

            if (applicableDate == default && !_values.ContainsKey(applicableDate))
                throw new InvalidOperationException(
                    $"No value found for date {valueDate}");

            return _values[applicableDate];
        }
        set => _values[valueDate] = value;
    }

    public void Set(DateOnly effectiveDate, T value) => _values[effectiveDate] = value;

    public IReadOnlyDictionary<DateOnly, T> Values => _values;
}
```

### 5.6 Instalment

```csharp
namespace NGCP.Core.Runtime;

/// <summary>
/// Represents a scheduled instalment payment.
/// </summary>
public sealed class Instalment
{
    /// <summary>Payment amount.</summary>
    public Money Amount { get; set; }

    /// <summary>True if manually set, false if calculated by solver.</summary>
    public bool IsFixed { get; set; }
}
```

### 5.7 Account

```csharp
namespace NGCP.Core.Runtime;

/// <summary>
/// Runtime account instance with positions, schedules, and transactions.
/// </summary>
public sealed class Account
{
    private readonly IExpressionEngine _expressionEngine;

    public required DateOnly StartDate { get; init; }
    public required string AccountTypeName { get; init; }

    public Dictionary<string, Position> Positions { get; } = new();
    public Dictionary<string, PropertyValue<decimal>> ValueDatedProperties { get; } = new();
    public Dictionary<string, object> Properties { get; } = new();
    public Dictionary<string, DateOnly> Dates { get; } = new();
    public Dictionary<string, Schedule> Schedules { get; } = new();
    public List<Transaction> Transactions { get; } = new();
    public Dictionary<string, Instalment> Instalments { get; } = new();

    public Account(IExpressionEngine expressionEngine)
    {
        _expressionEngine = expressionEngine;
    }

    /// <summary>
    /// Initializes the account from an account type configuration.
    /// </summary>
    public void Initialize(AccountType accountType)
    {
        ValidateProperties(accountType);
        InitializePositions(accountType);
        InitializeSchedules(accountType);
        InitializeInstalments(accountType);
    }

    /// <summary>
    /// Adds a transaction and applies its position rules.
    /// Returns the updated position balances.
    /// </summary>
    public Dictionary<string, Money> AddTransaction(
        Transaction transaction,
        TransactionType transactionType)
    {
        var updatedPositions = new Dictionary<string, Money>();

        foreach (var rule in transactionType.PositionRules)
        {
            var position = Positions[rule.PositionTypeName];
            position.ApplyOperation(rule.Operation, transaction.Amount);
            updatedPositions[rule.PositionTypeName] = position.Amount;
        }

        Transactions.Add(transaction);
        return updatedPositions;
    }

    /// <summary>
    /// Applies a calculated instalment amount to all non-fixed instalments.
    /// </summary>
    public void ApplyCalculatedInstalment(Money amount)
    {
        foreach (var instalment in Instalments.Values)
        {
            if (!instalment.IsFixed)
                instalment.Amount = amount;
        }
    }

    /// <summary>
    /// Evaluates an expression in the context of this account.
    /// </summary>
    public T Evaluate<T>(string expression, ExpressionContext context) =>
        _expressionEngine.Evaluate<T>(expression, context);

    /// <summary>
    /// Gets a position balance by name. Used by expressions.
    /// </summary>
    public decimal GetPositionAmount(string name) =>
        Positions.TryGetValue(name, out var position)
            ? position.Amount.Amount
            : throw new InvalidOperationException($"Position '{name}' not found");

    /// <summary>
    /// Gets a property value by name. Used by expressions.
    /// </summary>
    public object GetProperty(string name) =>
        Properties.TryGetValue(name, out var value)
            ? value
            : throw new InvalidOperationException($"Property '{name}' not found");

    /// <summary>
    /// Gets a date value by name. Used by expressions.
    /// </summary>
    public DateOnly GetDate(string name) =>
        Dates.TryGetValue(name, out var value)
            ? value
            : throw new InvalidOperationException($"Date '{name}' not found");

    private void ValidateProperties(AccountType accountType)
    {
        foreach (var propertyType in accountType.PropertyTypes)
        {
            if (propertyType.ValueDated)
            {
                if (!ValueDatedProperties.ContainsKey(propertyType.Name))
                    throw new InvalidOperationException(
                        $"Value-dated property '{propertyType.Name}' is required");
            }
            else if (propertyType.Required)
            {
                if (!Properties.ContainsKey(propertyType.Name))
                    throw new InvalidOperationException(
                        $"Property '{propertyType.Name}' is required");
            }
        }
    }

    private void InitializePositions(AccountType accountType)
    {
        foreach (var transactionType in accountType.TransactionTypes)
        {
            foreach (var rule in transactionType.PositionRules)
            {
                if (!Positions.ContainsKey(rule.PositionTypeName))
                    Positions[rule.PositionTypeName] = new Position();
            }
        }
    }

    private void InitializeSchedules(AccountType accountType)
    {
        foreach (var scheduleType in accountType.ScheduleTypes)
        {
            if (Schedules.ContainsKey(scheduleType.Name))
                continue;

            var context = CreateExpressionContext(accountType, StartDate);

            var schedule = new Schedule
            {
                StartDate = _expressionEngine.Evaluate<DateOnly>(
                    scheduleType.StartDateExpression, context),
                EndType = scheduleType.EndType,
                Frequency = scheduleType.Frequency,
                Interval = _expressionEngine.Evaluate<int>(
                    scheduleType.IntervalExpression, context),
                Adjustment = scheduleType.BusinessDayAdjustment,
                EndDate = scheduleType.EndDateExpression != null
                    ? _expressionEngine.Evaluate<DateOnly>(scheduleType.EndDateExpression, context)
                    : null,
                NumberOfRepeats = scheduleType.NumberOfRepeatsExpression != null
                    ? _expressionEngine.Evaluate<int>(scheduleType.NumberOfRepeatsExpression, context)
                    : 0
            };

            Schedules[scheduleType.Name] = schedule;
        }
    }

    private void InitializeInstalments(AccountType accountType)
    {
        if (accountType.InstalmentType == null || Instalments.Count > 0)
            return;

        var schedule = Schedules[accountType.InstalmentType.ScheduleName];
        foreach (var date in schedule.GetAllDates(StartDate.AddYears(50)))
        {
            var key = date.ToString("yyyy-MM-dd");
            Instalments[key] = new Instalment { Amount = Money.Zero, IsFixed = false };
        }
    }

    private ExpressionContext CreateExpressionContext(AccountType accountType, DateOnly valueDate) =>
        new()
        {
            Account = this,
            AccountType = accountType,
            ValueDate = valueDate
        };
}
```

---

## 6. Expression Engine

### 6.1 IExpressionEngine

```csharp
namespace NGCP.Core.Expressions;

/// <summary>
/// Abstraction for expression evaluation, enabling testability and alternative implementations.
/// </summary>
public interface IExpressionEngine
{
    /// <summary>Evaluates an expression and returns the result.</summary>
    T Evaluate<T>(string expression, ExpressionContext context);

    /// <summary>Compiles an expression for repeated evaluation.</summary>
    CompiledExpression<T> Compile<T>(string expression);
}
```

### 6.2 ExpressionContext

```csharp
namespace NGCP.Core.Expressions;

/// <summary>
/// Context provided to expressions during evaluation.
/// </summary>
public sealed class ExpressionContext
{
    /// <summary>The account being processed.</summary>
    public required Account Account { get; init; }

    /// <summary>The account type configuration.</summary>
    public required AccountType AccountType { get; init; }

    /// <summary>Current value date for the calculation.</summary>
    public required DateOnly ValueDate { get; init; }

    /// <summary>The trigger transaction (for triggered transactions only).</summary>
    public Transaction? TriggerTransaction { get; init; }
}
```

### 6.3 FleeExpressionEngine

```csharp
namespace NGCP.Core.Expressions;

using Flee.PublicTypes;
using System.Collections.Concurrent;

/// <summary>
/// Flee-based expression engine with banking function support.
/// </summary>
public sealed class FleeExpressionEngine : IExpressionEngine
{
    private readonly ExpressionContext _baseContext;
    private readonly ConcurrentDictionary<string, object> _compiledCache = new();

    public FleeExpressionEngine()
    {
        _baseContext = new ExpressionContext();

        // Register banking functions
        _baseContext.Imports.AddType(typeof(BankingFunctions));
        _baseContext.Imports.AddType(typeof(Math));
        _baseContext.Imports.AddType(typeof(Convert));
        _baseContext.Imports.AddType(typeof(decimal));
    }

    public T Evaluate<T>(string expression, Expressions.ExpressionContext context)
    {
        var fleeContext = CreateFleeContext(context);
        var compiled = fleeContext.CompileGeneric<T>(expression);
        return compiled.Evaluate();
    }

    public CompiledExpression<T> Compile<T>(string expression)
    {
        var cacheKey = $"{expression}:{typeof(T).Name}";

        if (_compiledCache.TryGetValue(cacheKey, out var cached))
            return (CompiledExpression<T>)cached;

        var fleeContext = new Flee.PublicTypes.ExpressionContext(_baseContext);
        var compiled = new CompiledExpression<T>(
            fleeContext.CompileGeneric<T>(expression),
            fleeContext);

        _compiledCache[cacheKey] = compiled;
        return compiled;
    }

    private Flee.PublicTypes.ExpressionContext CreateFleeContext(
        Expressions.ExpressionContext context)
    {
        var fleeContext = new Flee.PublicTypes.ExpressionContext(_baseContext);

        // Add account as variable
        fleeContext.Variables["account"] = new AccountExpressionWrapper(context.Account);
        fleeContext.Variables["accountType"] = new AccountTypeExpressionWrapper(context.AccountType);
        fleeContext.Variables["value_date"] = context.ValueDate;

        if (context.TriggerTransaction != null)
            fleeContext.Variables["transaction"] = context.TriggerTransaction;

        return fleeContext;
    }
}

/// <summary>
/// Wrapper to expose Account properties to expressions.
/// </summary>
internal sealed class AccountExpressionWrapper
{
    private readonly Account _account;

    public AccountExpressionWrapper(Account account) => _account = account;

    public DateOnly start_date => _account.StartDate;

    // Dynamic property access for positions
    public decimal this[string name] => _account.GetPositionAmount(name);

    // Named position shortcuts (common ones)
    public decimal current => _account.GetPositionAmount("current");
    public decimal principal => _account.GetPositionAmount("principal");
    public decimal accrued => _account.GetPositionAmount("accrued");
}

/// <summary>
/// Wrapper to expose AccountType rate types to expressions.
/// </summary>
internal sealed class AccountTypeExpressionWrapper
{
    private readonly AccountType _accountType;

    public AccountTypeExpressionWrapper(AccountType accountType) => _accountType = accountType;

    public RateType interest => _accountType.GetRateType("interest");
}
```

### 6.4 BankingFunctions

```csharp
namespace NGCP.Core.Expressions;

/// <summary>
/// Banking calculation functions available in Flee expressions.
/// All functions are stateless and thread-safe.
/// </summary>
public static class BankingFunctions
{
    /// <summary>
    /// Calculate simple interest: Principal * Rate * Days / DaysInYear
    /// </summary>
    public static decimal SimpleInterest(
        decimal principal,
        decimal rate,
        int days,
        int daysInYear = 365) =>
        principal * rate * days / daysInYear;

    /// <summary>
    /// Calculate compound interest.
    /// </summary>
    public static decimal CompoundInterest(
        decimal principal,
        decimal rate,
        int periods,
        int compoundingFrequency)
    {
        var factor = (double)(1 + rate / compoundingFrequency);
        var power = compoundingFrequency * periods;
        return principal * (decimal)Math.Pow(factor, power) - principal;
    }

    /// <summary>
    /// Round to specified decimal places using banker's rounding.
    /// </summary>
    public static decimal Round(decimal value, int decimals = 2) =>
        Math.Round(value, decimals, MidpointRounding.ToEven);

    /// <summary>
    /// Return absolute value.
    /// </summary>
    public static decimal Abs(decimal value) => Math.Abs(value);

    /// <summary>
    /// Return the larger of two values.
    /// </summary>
    public static decimal Max(decimal a, decimal b) => Math.Max(a, b);

    /// <summary>
    /// Return the smaller of two values.
    /// </summary>
    public static decimal Min(decimal a, decimal b) => Math.Min(a, b);

    /// <summary>
    /// Calculate minimum payment for credit products.
    /// </summary>
    public static decimal MinimumPayment(
        decimal balance,
        decimal minPaymentPercent,
        decimal minPaymentFloor) =>
        Math.Max(balance * minPaymentPercent, Math.Min(balance, minPaymentFloor));

    /// <summary>
    /// PMT formula for amortization payment calculation.
    /// </summary>
    public static decimal AmortizationPayment(
        decimal principal,
        decimal annualRate,
        int totalPeriods)
    {
        if (annualRate == 0) return principal / totalPeriods;

        var monthlyRate = annualRate / 12;
        var factor = (decimal)Math.Pow((double)(1 + monthlyRate), totalPeriods);
        return principal * (monthlyRate * factor) / (factor - 1);
    }
}
```

### 6.5 CompiledExpression

```csharp
namespace NGCP.Core.Expressions;

using Flee.PublicTypes;

/// <summary>
/// Wrapper for a compiled Flee expression.
/// </summary>
public sealed class CompiledExpression<T>
{
    internal IGenericExpression<T> Expression { get; }
    internal ExpressionContext Context { get; }

    internal CompiledExpression(IGenericExpression<T> expression, ExpressionContext context)
    {
        Expression = expression;
        Context = context;
    }

    public T Evaluate() => Expression.Evaluate();
}
```

---

## 7. Account Valuation (Forecasting)

### 7.1 TransactionTrace

```csharp
namespace NGCP.Core.Valuation;

/// <summary>
/// Audit record capturing a transaction and resulting position states.
/// </summary>
public sealed record TransactionTrace
{
    public required Transaction Transaction { get; init; }
    public required IReadOnlyDictionary<string, Money> Positions { get; init; }

    public override string ToString() =>
        $"{Transaction.ValueDate} {Transaction.TransactionType} {Transaction.Amount} {string.Join(", ", Positions.Select(p => $"{p.Key}={p.Value}"))}";
}
```

### 7.2 TransactionDifference

```csharp
namespace NGCP.Core.Valuation;

/// <summary>
/// Represents the difference between original and new transaction sets.
/// </summary>
public sealed record TransactionDifference
{
    public required DateOnly ValueDate { get; init; }
    public required string TransactionType { get; init; }
    public required Money Amount { get; init; }
    public IReadOnlyList<Transaction> Original { get; init; } = [];
    public IReadOnlyList<Transaction> New { get; init; } = [];
}
```

### 7.3 AccountValuation

```csharp
namespace NGCP.Core.Valuation;

/// <summary>
/// Orchestrates account forecasting and transaction processing.
/// Processes accounts day-by-day, executing scheduled and triggered transactions.
/// </summary>
public sealed class AccountValuation
{
    private readonly Account _account;
    private readonly AccountType _accountType;
    private readonly IExpressionEngine _expressionEngine;
    private readonly DateOnly _actionDate;
    private readonly bool _trace;
    private readonly List<TransactionTrace> _traceList = new();

    public AccountValuation(
        Account account,
        AccountType accountType,
        IExpressionEngine expressionEngine,
        DateOnly actionDate,
        bool trace = false)
    {
        _account = account;
        _accountType = accountType;
        _expressionEngine = expressionEngine;
        _actionDate = actionDate;
        _trace = trace;
    }

    /// <summary>Gets the transaction trace if tracing is enabled.</summary>
    public IReadOnlyList<TransactionTrace> TraceList => _traceList;

    /// <summary>
    /// Resets account state for re-forecasting.
    /// </summary>
    public void InitAccount()
    {
        foreach (var position in _account.Positions.Values)
            position.Reset();

        _account.Transactions.Clear();
        _traceList.Clear();
    }

    /// <summary>
    /// Forecasts account state from start date to specified end date.
    /// </summary>
    public void Forecast(
        DateOnly toValueDate,
        IReadOnlyDictionary<DateOnly, List<ExternalTransaction>> externalTransactions)
    {
        var valueDate = _account.StartDate;

        StartOfDay(valueDate);
        ProcessExternalTransactions(valueDate, externalTransactions);

        while (valueDate < toValueDate)
        {
            EndOfDay(valueDate);
            valueDate = valueDate.AddDays(1);
            StartOfDay(valueDate);
            ProcessExternalTransactions(valueDate, externalTransactions);
        }
    }

    /// <summary>
    /// Process start-of-day scheduled transactions.
    /// </summary>
    public void StartOfDay(DateOnly valueDate)
    {
        foreach (var scheduled in _accountType.ScheduledTransactions)
        {
            if (scheduled.Timing == ScheduledTransactionTiming.StartOfDay)
                CreateTransactionIfDue(valueDate, scheduled);
        }

        // Process instalments at start of day
        ProcessInstalments(valueDate, ScheduledTransactionTiming.StartOfDay);
    }

    /// <summary>
    /// Process end-of-day scheduled transactions.
    /// </summary>
    public void EndOfDay(DateOnly valueDate)
    {
        foreach (var scheduled in _accountType.ScheduledTransactions)
        {
            if (scheduled.Timing == ScheduledTransactionTiming.EndOfDay)
                CreateTransactionIfDue(valueDate, scheduled);
        }

        // Process instalments at end of day
        ProcessInstalments(valueDate, ScheduledTransactionTiming.EndOfDay);
    }

    /// <summary>
    /// Process external transactions for a specific date.
    /// </summary>
    public void ProcessExternalTransactions(
        DateOnly valueDate,
        IReadOnlyDictionary<DateOnly, List<ExternalTransaction>> externalTransactions)
    {
        if (!externalTransactions.TryGetValue(valueDate, out var transactions))
            return;

        foreach (var external in transactions)
        {
            var transactionType = _accountType.GetTransactionType(external.TransactionTypeName);
            CreateTransaction(transactionType, valueDate, external.Amount, systemGenerated: false);
        }
    }

    /// <summary>
    /// Solves for instalment amount that achieves zero target position.
    /// Uses Brent's method for root finding.
    /// </summary>
    public Money SolveInstalment()
    {
        if (_accountType.InstalmentType == null)
            throw new InvalidOperationException("Account type has no instalment configuration");

        var solver = new BrentSolver();
        var amount = solver.Solve(
            CalculateForInstalment,
            -100_000_000m,
            100_000_000m,
            tolerance: 0.01m);

        var roundedAmount = new Money(Math.Round(amount, 2));
        _account.ApplyCalculatedInstalment(roundedAmount);
        return roundedAmount;
    }

    private decimal CalculateForInstalment(decimal value)
    {
        InitAccount();
        _account.ApplyCalculatedInstalment(new Money(value));

        var endDate = _account.GetDate(_accountType.InstalmentType!.SolveForDate);
        Forecast(endDate, new Dictionary<DateOnly, List<ExternalTransaction>>());

        var position = _account.Positions[_accountType.InstalmentType.SolveForZeroPosition];
        return position.Amount.Amount;
    }

    private void ProcessInstalments(DateOnly valueDate, ScheduledTransactionTiming timing)
    {
        if (_accountType.InstalmentType == null)
            return;

        if (_accountType.InstalmentType.Timing != timing)
            return;

        var key = valueDate.ToString("yyyy-MM-dd");
        if (!_account.Instalments.TryGetValue(key, out var instalment))
            return;

        var transactionType = _accountType.GetTransactionType(
            _accountType.InstalmentType.TransactionType);
        CreateTransaction(transactionType, valueDate, instalment.Amount, systemGenerated: true);
    }

    private void CreateTransactionIfDue(DateOnly valueDate, ScheduledTransaction scheduled)
    {
        var schedule = _account.Schedules[scheduled.ScheduleName];
        if (!schedule.IsDue(valueDate))
            return;

        var transactionType = _accountType.GetTransactionType(scheduled.GeneratedTransactionType);
        CreateCalculatedTransaction(valueDate, transactionType, scheduled.AmountExpression);
    }

    private void CreateCalculatedTransaction(
        DateOnly valueDate,
        TransactionType transactionType,
        string amountExpression)
    {
        var context = new ExpressionContext
        {
            Account = _account,
            AccountType = _accountType,
            ValueDate = valueDate
        };

        var amount = _expressionEngine.Evaluate<decimal>(amountExpression, context);

        if (!transactionType.MaximumPrecision)
            amount = Math.Round(amount, 2);

        if (amount != 0)
            CreateTransaction(transactionType, valueDate, new Money(amount), systemGenerated: true);
    }

    private void CreateTransaction(
        TransactionType transactionType,
        DateOnly valueDate,
        Money amount,
        bool systemGenerated)
    {
        var transaction = new Transaction
        {
            ActionDate = _actionDate,
            ValueDate = valueDate,
            TransactionType = transactionType.Name,
            Amount = amount,
            SystemGenerated = systemGenerated
        };

        var positions = _account.AddTransaction(transaction, transactionType);

        if (_trace)
        {
            _traceList.Add(new TransactionTrace
            {
                Transaction = transaction,
                Positions = positions.ToDictionary(p => p.Key, p => p.Value)
            });
        }

        // Check for triggered transactions
        var triggered = _accountType.GetTriggeredTransaction(transactionType.Name);
        if (triggered != null)
        {
            var triggerContext = new ExpressionContext
            {
                Account = _account,
                AccountType = _accountType,
                ValueDate = valueDate,
                TriggerTransaction = transaction
            };

            var triggerAmount = _expressionEngine.Evaluate<decimal>(
                triggered.AmountExpression, triggerContext);

            var generatedType = _accountType.GetTransactionType(triggered.GeneratedTransactionType);
            CreateTransaction(generatedType, valueDate, new Money(triggerAmount), systemGenerated: true);
        }
    }
}
```

---

## 8. Calendar System

### 8.1 HolidayDate

```csharp
namespace NGCP.Core.Calendar;

/// <summary>
/// Represents a holiday date with description.
/// </summary>
public sealed record HolidayDate
{
    public required string Description { get; init; }
    public required DateOnly Value { get; init; }
}
```

### 8.2 BusinessDayCalculation

```csharp
namespace NGCP.Core.Calendar;

/// <summary>
/// Business day calculation rules.
/// </summary>
public enum BusinessDayCalculation
{
    AnyDay,
    PreviousBusinessDay,
    NextBusinessDay,
    ClosestBusinessDayOrNext,
    NextBusinessDayThisMonthOrPrevious
}
```

### 8.3 Calendar

```csharp
namespace NGCP.Core.Calendar;

/// <summary>
/// Manages business day calculations with holiday support.
/// </summary>
public sealed class Calendar
{
    public required string Name { get; init; }
    public bool IsDefault { get; init; }

    private readonly List<HolidayDate> _holidays = new();
    private Dictionary<DateOnly, HolidayDate>? _holidaysMap;

    public IReadOnlyList<HolidayDate> Holidays => _holidays;

    /// <summary>
    /// Adds a holiday to the calendar.
    /// </summary>
    public Calendar Add(string description, DateOnly value)
    {
        _holidays.Add(new HolidayDate { Description = description, Value = value });
        _holidaysMap = null; // Invalidate cache
        return this;
    }

    /// <summary>
    /// Determines if the specified date is a business day.
    /// </summary>
    public bool IsBusinessDay(DateOnly date)
    {
        // Weekend check
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return false;

        // Holiday check
        return !GetHolidaysMap().ContainsKey(date);
    }

    /// <summary>
    /// Gets the adjusted business day based on the calculation rule.
    /// </summary>
    public DateOnly GetCalculatedBusinessDay(DateOnly date, BusinessDayCalculation adjustment)
    {
        if (adjustment == BusinessDayCalculation.AnyDay)
            return date;

        if (adjustment == BusinessDayCalculation.PreviousBusinessDay)
            return GetPreviousBusinessDay(date);

        if (adjustment == BusinessDayCalculation.NextBusinessDay)
            return GetNextBusinessDay(date);

        var previous = GetPreviousBusinessDay(date);
        var next = GetNextBusinessDay(date);

        if (adjustment == BusinessDayCalculation.ClosestBusinessDayOrNext)
        {
            var daysToPrevious = (date.ToDateTime(TimeOnly.MinValue) -
                                  previous.ToDateTime(TimeOnly.MinValue)).Days;
            var daysToNext = (next.ToDateTime(TimeOnly.MinValue) -
                              date.ToDateTime(TimeOnly.MinValue)).Days;

            return daysToNext <= daysToPrevious ? next : previous;
        }

        // NextBusinessDayThisMonthOrPrevious
        return next.Month == date.Month ? next : previous;
    }

    /// <summary>
    /// Gets the previous business day (inclusive if date is a business day).
    /// </summary>
    public DateOnly GetPreviousBusinessDay(DateOnly date)
    {
        while (!IsBusinessDay(date))
            date = date.AddDays(-1);
        return date;
    }

    /// <summary>
    /// Gets the next business day (inclusive if date is a business day).
    /// </summary>
    public DateOnly GetNextBusinessDay(DateOnly date)
    {
        while (!IsBusinessDay(date))
            date = date.AddDays(1);
        return date;
    }

    private Dictionary<DateOnly, HolidayDate> GetHolidaysMap()
    {
        return _holidaysMap ??= _holidays.ToDictionary(h => h.Value, h => h);
    }
}
```

---

## 9. Amortization Solver

### 9.1 IAmortizationSolver

```csharp
namespace NGCP.Core.Amortization;

/// <summary>
/// Interface for numerical solvers that find roots of functions.
/// </summary>
public interface IAmortizationSolver
{
    /// <summary>
    /// Finds x where f(x) = 0 within the interval [a, b].
    /// </summary>
    decimal Solve(Func<decimal, decimal> function, decimal a, decimal b, decimal tolerance);
}
```

### 9.2 BrentSolver

```csharp
namespace NGCP.Core.Amortization;

/// <summary>
/// Brent's method for finding roots.
/// Combines bisection, secant, and inverse quadratic interpolation.
/// </summary>
public sealed class BrentSolver : IAmortizationSolver
{
    private const int MaxIterations = 100;

    public decimal Solve(Func<decimal, decimal> f, decimal a, decimal b, decimal tolerance)
    {
        var fa = f(a);
        var fb = f(b);

        if (fa * fb > 0)
            throw new ArgumentException("Function must have opposite signs at interval endpoints");

        if (Math.Abs(fa) < Math.Abs(fb))
        {
            (a, b) = (b, a);
            (fa, fb) = (fb, fa);
        }

        var c = a;
        var fc = fa;
        var mflag = true;
        var d = 0m;

        for (var i = 0; i < MaxIterations; i++)
        {
            if (Math.Abs(fb) < tolerance || Math.Abs(b - a) < tolerance)
                return b;

            decimal s;
            if (fa != fc && fb != fc)
            {
                // Inverse quadratic interpolation
                s = a * fb * fc / ((fa - fb) * (fa - fc)) +
                    b * fa * fc / ((fb - fa) * (fb - fc)) +
                    c * fa * fb / ((fc - fa) * (fc - fb));
            }
            else
            {
                // Secant method
                s = b - fb * (b - a) / (fb - fa);
            }

            // Bisection fallback conditions
            var condition1 = (s < (3 * a + b) / 4 || s > b);
            var condition2 = mflag && Math.Abs(s - b) >= Math.Abs(b - c) / 2;
            var condition3 = !mflag && Math.Abs(s - b) >= Math.Abs(c - d) / 2;
            var condition4 = mflag && Math.Abs(b - c) < tolerance;
            var condition5 = !mflag && Math.Abs(c - d) < tolerance;

            if (condition1 || condition2 || condition3 || condition4 || condition5)
            {
                s = (a + b) / 2;
                mflag = true;
            }
            else
            {
                mflag = false;
            }

            var fs = f(s);
            d = c;
            c = b;
            fc = fb;

            if (fa * fs < 0)
            {
                b = s;
                fb = fs;
            }
            else
            {
                a = s;
                fa = fs;
            }

            if (Math.Abs(fa) < Math.Abs(fb))
            {
                (a, b) = (b, a);
                (fa, fb) = (fb, fa);
            }
        }

        throw new InvalidOperationException($"Solver did not converge after {MaxIterations} iterations");
    }
}
```

---

## 10. Serialization

### 10.1 YamlConfigurationLoader

```csharp
namespace NGCP.Core.Serialization;

using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

/// <summary>
/// Loads AccountType configurations from YAML files.
/// </summary>
public sealed class YamlConfigurationLoader
{
    private readonly IDeserializer _deserializer;

    public YamlConfigurationLoader()
    {
        _deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();
    }

    /// <summary>
    /// Loads an AccountType from a YAML file.
    /// </summary>
    public AccountType LoadFromFile(string filePath)
    {
        var yaml = File.ReadAllText(filePath);
        return LoadFromString(yaml);
    }

    /// <summary>
    /// Loads an AccountType from a YAML string.
    /// </summary>
    public AccountType LoadFromString(string yaml) =>
        _deserializer.Deserialize<AccountType>(yaml);

    /// <summary>
    /// Loads an AccountType from a stream.
    /// </summary>
    public AccountType LoadFromStream(Stream stream)
    {
        using var reader = new StreamReader(stream);
        return _deserializer.Deserialize<AccountType>(reader);
    }
}
```

---

## 11. Usage Examples

### 11.1 Savings Account Forecast

```csharp
// Load account type from YAML
var loader = new YamlConfigurationLoader();
var accountType = loader.LoadFromFile("savings_account.yaml");

// Create expression engine
var expressionEngine = new FleeExpressionEngine();

// Create account with required properties
var account = new Account(expressionEngine)
{
    StartDate = new DateOnly(2024, 1, 1),
    AccountTypeName = accountType.Name
};

// Set properties
account.Properties["monthlyFee"] = 5.00m;
account.ValueDatedProperties["withholdingTax"] = new PropertyValue<decimal>();
account.ValueDatedProperties["withholdingTax"][new DateOnly(2024, 1, 1)] = 0.15m;

// Initialize from account type
account.Initialize(accountType);

// Create valuation engine
var valuation = new AccountValuation(
    account,
    accountType,
    expressionEngine,
    actionDate: DateOnly.FromDateTime(DateTime.Today),
    trace: true);

// Define external transactions
var externalTransactions = new Dictionary<DateOnly, List<ExternalTransaction>>
{
    [new DateOnly(2024, 1, 1)] = new()
    {
        new ExternalTransaction
        {
            TransactionTypeName = "deposit",
            Amount = new Money(10000m),
            ValueDate = new DateOnly(2024, 1, 1)
        }
    }
};

// Forecast to end of year
valuation.Forecast(new DateOnly(2024, 12, 31), externalTransactions);

// Print results
Console.WriteLine($"Current Balance: {account.Positions["current"].Amount}");
Console.WriteLine($"Transactions: {account.Transactions.Count}");

foreach (var trace in valuation.TraceList.Take(10))
{
    Console.WriteLine(trace);
}
```

### 11.2 Loan with Instalment Solving

```csharp
// Load loan account type
var accountType = loader.LoadFromFile("loan.yaml");

// Create account
var account = new Account(expressionEngine)
{
    StartDate = new DateOnly(2024, 1, 1),
    AccountTypeName = accountType.Name
};

// Set required properties and dates
account.Properties["advance"] = 100000m;
account.Properties["payment"] = 0m;
account.Dates["accrual_start"] = new DateOnly(2024, 1, 1);
account.Dates["end_date"] = new DateOnly(2029, 1, 1); // 5 year loan

// Initialize
account.Initialize(accountType);

// Create valuation and solve for payment
var valuation = new AccountValuation(
    account, accountType, expressionEngine,
    actionDate: DateOnly.FromDateTime(DateTime.Today));

var monthlyPayment = valuation.SolveInstalment();
Console.WriteLine($"Monthly Payment: {monthlyPayment}");

// Forecast with solved payment
valuation.InitAccount();
valuation.Forecast(new DateOnly(2029, 1, 1), new Dictionary<DateOnly, List<ExternalTransaction>>());

Console.WriteLine($"Final Principal: {account.Positions["principal"].Amount}");
```

---

## 12. YAML Configuration Examples

### 12.1 Savings Account

```yaml
name: savingsAccount
label: Savings Account

position_types:
  - name: current
    label: Current Balance
  - name: accrued
    label: Interest Accrued
  - name: withholding
    label: Withholding Tax

transaction_types:
  - name: deposit
    label: Deposit
    position_rules:
      - operation: credit
        position_type_name: current

  - name: fee
    label: Monthly Fee
    position_rules:
      - operation: debit
        position_type_name: current

  - name: interestAccrued
    label: Interest Accrued
    position_rules:
      - operation: credit
        position_type_name: accrued
    maximum_precision: true

  - name: capitalized
    label: Interest Capitalized
    position_rules:
      - operation: credit
        position_type_name: current
      - operation: debit
        position_type_name: accrued

  - name: withholdingTax
    label: Withholding Tax
    position_rules:
      - operation: credit
        position_type_name: withholding

rate_types:
  interest:
    name: interest
    label: Interest Rate
    rate_tiers:
      "2024-01-01":
        - from_amount: 0
          to_amount: 10000
          rate: 0.03
        - from_amount: 10000
          to_amount: 100000
          rate: 0.035
        - from_amount: 100000
          to_amount: 999999999
          rate: 0.04

property_types:
  - name: monthlyFee
    label: Monthly Fee
    data_type: decimal
    required: true

  - name: withholdingTax
    label: Withholding Tax Rate
    data_type: decimal
    required: true
    value_dated: true

schedule_types:
  - name: accrual
    label: Daily Accrual
    frequency: daily
    end_type: no_end
    business_day_adjustment: no_adjustment
    interval_expression: "1"
    start_date_expression: "account.start_date"

  - name: compounding
    label: Monthly Compounding
    frequency: monthly
    end_type: no_end
    business_day_adjustment: no_adjustment
    interval_expression: "1"
    start_date_expression: "account.start_date.AddMonths(1).AddDays(-1)"

scheduled_transactions:
  - schedule_name: accrual
    timing: end_of_day
    generated_transaction_type: interestAccrued
    amount_expression: "account.current * accountType.interest.GetRate(value_date, account.current) / 365"

  - schedule_name: compounding
    timing: end_of_day
    generated_transaction_type: capitalized
    amount_expression: "account.accrued"

  - schedule_name: compounding
    timing: end_of_day
    generated_transaction_type: fee
    amount_expression: "account.monthlyFee[value_date]"

triggered_transactions:
  - trigger_transaction_type_name: capitalized
    generated_transaction_type: withholdingTax
    amount_expression: "transaction.Amount * account.withholdingTax[value_date]"
```

### 12.2 Loan Account

```yaml
name: loan
label: Term Loan

position_types:
  - name: principal
    label: Principal
  - name: accrued
    label: Interest Accrued
  - name: interest_capitalized
    label: Interest Capitalized

transaction_types:
  - name: advance
    label: Loan Advance
    position_rules:
      - operation: credit
        position_type_name: principal

  - name: interestAccrued
    label: Interest Accrued
    maximum_precision: true
    position_rules:
      - operation: credit
        position_type_name: accrued

  - name: interestCapitalized
    label: Interest Capitalized
    position_rules:
      - operation: credit
        position_type_name: interest_capitalized
      - operation: debit
        position_type_name: accrued
      - operation: credit
        position_type_name: principal

  - name: redemption
    label: Principal Redemption
    position_rules:
      - operation: debit
        position_type_name: principal

date_types:
  - name: accrual_start
    label: Accrual Start Date
    required: true
  - name: end_date
    label: Maturity Date
    required: true

property_types:
  - name: advance
    label: Advance Amount
    data_type: decimal
    required: true
  - name: payment
    label: Payment Amount
    data_type: decimal
    required: true

rate_types:
  interest:
    name: interest
    label: Interest Rate
    rate_tiers:
      "2024-01-01":
        - from_amount: 0
          to_amount: 2000000
          rate: 0.0304
        - from_amount: 2000000
          to_amount: 10000000
          rate: 0.025
        - from_amount: 10000000
          to_amount: 999999999999
          rate: 0.02

schedule_types:
  - name: accrual
    label: Daily Accrual
    frequency: daily
    end_type: no_end
    business_day_adjustment: no_adjustment
    interval_expression: "1"
    start_date_expression: "account.start_date"

  - name: interest
    label: Monthly Interest
    frequency: monthly
    end_type: no_end
    business_day_adjustment: no_adjustment
    interval_expression: "1"
    start_date_expression: "account.start_date"
    end_date_expression: "account.end_date"
    include_dates_expression: "account.end_date"

  - name: redemption
    label: Monthly Redemption
    frequency: monthly
    end_type: end_date
    business_day_adjustment: no_adjustment
    interval_expression: "1"
    start_date_expression: "account.start_date.AddMonths(1)"
    end_date_expression: "account.end_date"
    include_dates_expression: "account.end_date"

  - name: advance
    label: Initial Advance
    frequency: daily
    end_type: end_date
    business_day_adjustment: no_adjustment
    interval_expression: "1"
    start_date_expression: "account.start_date"
    end_date_expression: "account.start_date"

scheduled_transactions:
  - schedule_name: accrual
    timing: end_of_day
    generated_transaction_type: interestAccrued
    amount_expression: "account.principal * accountType.interest.GetRate(value_date, account.principal) / 365"

  - schedule_name: interest
    timing: end_of_day
    generated_transaction_type: interestCapitalized
    amount_expression: "account.accrued"

  - schedule_name: advance
    timing: start_of_day
    generated_transaction_type: advance
    amount_expression: "account.advance"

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

---

## 13. Testing Strategy

### 13.1 Unit Tests

```
NGCP.Core.Tests/
├── Primitives/
│   ├── MoneyTests.cs
│   └── RateTierTests.cs
├── Configuration/
│   ├── RateTypeTests.cs
│   └── AccountTypeTests.cs
├── Runtime/
│   ├── PositionTests.cs
│   ├── ScheduleTests.cs
│   └── AccountTests.cs
├── Expressions/
│   ├── BankingFunctionsTests.cs
│   └── FleeExpressionEngineTests.cs
├── Valuation/
│   ├── AccountValuationTests.cs
│   └── SavingsAccountIntegrationTests.cs
├── Calendar/
│   └── CalendarTests.cs
├── Amortization/
│   └── BrentSolverTests.cs
└── Serialization/
    └── YamlConfigurationLoaderTests.cs
```

### 13.2 Test Categories

| Category | Description | Examples |
|----------|-------------|----------|
| **Unit** | Isolated component tests | Money arithmetic, RateTier.Contains() |
| **Integration** | Multi-component tests | Full savings account forecast |
| **Snapshot** | Golden file comparisons | Transaction trace output |
| **Property** | Invariant verification | Money + (-Money) = Zero |

### 13.3 Test Fixtures

JSON/YAML fixtures from the reference implementation:
- `savings_account.json` - Savings account configuration
- `loan.json` - Loan account configuration

---

## 14. Dependencies

### 14.1 NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| `Flee` | 2.0.x | Expression evaluation |
| `YamlDotNet` | 15.x | YAML configuration parsing |

### 14.2 Target Framework

- **.NET 9.0** (or .NET 8.0 LTS)
- **C# 12+** language features

---

## 15. Future Considerations

### 15.1 Not In Scope (Handled Elsewhere)

- **Persistence**: Marten/PostgreSQL in `NGCP.Infrastructure`
- **Event Sourcing**: Wolverine in `NGCP.Application`
- **Multi-tenancy**: Session-based isolation in `NGCP.Application`
- **API Layer**: ASP.NET Core in `NGCP.Web`

### 15.2 Potential Enhancements

- **Multi-currency**: Position-level currency for cross-currency accounts
- **Limit Management**: Credit limits, overdraft protection
- **Promotional Rates**: Time-bound promotional rate structures
- **External Events**: Webhook publishing for transaction events
- **Audit Trail**: Transaction modification tracking

---

## Appendix A: Reference Implementation Mapping

| Python (`transaction-accounts`) | C# (`NGCP.Core`) |
|--------------------------------|------------------|
| `metadata.py` | `Configuration/*.cs` |
| `runtime.py` | `Runtime/*.cs`, `Valuation/*.cs` |
| `AccountType` | `AccountType` |
| `PositionType` | `PositionType` |
| `TransactionType` | `TransactionType` |
| `PositionRule` | `PositionRule` |
| `RateType` | `RateType` |
| `ScheduleType` | `ScheduleType` |
| `ScheduledTransaction` | `ScheduledTransaction` |
| `TriggeredTransaction` | `TriggeredTransaction` |
| `PropertyType` | `PropertyType` |
| `InstalmentType` | `InstalmentType` |
| `Account` | `Account` |
| `Position` | `Position` |
| `Transaction` | `Transaction` |
| `Schedule` | `Schedule` |
| `PropertyValue` | `PropertyValue<T>` |
| `AccountValuation` | `AccountValuation` |
| `Calendar` | `Calendar` |
| Python `eval()` | Flee expression engine |
| `scipy.optimize.brentq` | `BrentSolver` |

---

*Document Version: 1.0.0*
*Last Updated: 2026-02-03*
