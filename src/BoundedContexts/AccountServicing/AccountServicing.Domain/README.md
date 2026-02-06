# AccountServicing.Domain

Domain models for financial account servicing, implementing core concepts from treasury and lending systems.

## Overview

This library provides a complete account valuation engine that calculates interest accruals, processes scheduled transactions, and maintains position balances over time. It's designed to match the behavior of legacy CreditPlus VB6 systems.

## Core Concepts

### Configuration (Product Definition)

| Class | Purpose |
|-------|---------|
| `AccountType` | Product definition containing all rules for an account type |
| `TransactionType` | Defines a transaction and its effect on positions |
| `PositionType` | Balance bucket (e.g., Principal, InterestAccrued) |
| `PositionRule` | How a transaction affects a position (Debit/Credit) |
| `ScheduleType` | Template for generating date schedules |
| `ScheduledTransaction` | Links a schedule to a transaction type |
| `RateType` | Interest rate tiers and lookups |
| `InstalmentType` | Configuration for instalment calculations |

### Runtime (Account Instance)

| Class | Purpose |
|-------|---------|
| `Account` | An instance of an account with positions, schedules, properties |
| `AccountValuation` | Engine that forecasts transactions over time |
| `Position` | Current balance for a position type |
| `Schedule` | Concrete schedule with dates |
| `Transaction` | A single transaction record |
| `Calendar` | Business day calendar with holidays |
| `PropertyValue` | Time-varying property values |

## Day Count Conventions

The library supports multiple day count conventions for interest calculations:

| Convention | Divisor | Description |
|------------|---------|-------------|
| Actual/365 | 365 | Actual days divided by 365 |
| Actual/360 | 360 | Actual days divided by 360 |
| 30/360 | 360 | 30 days per month, uses `DayFactor30360()` |
| Actual/Actual | Varies | Uses `DaysInYear(date)` |

### 30/360 Day Factor

The 30/360 convention treats each month as having exactly 30 days:

```csharp
// DateUtility.DayFactor30360(valueDate) returns:
// - Normal days: 1
// - Feb 28 (non-leap): 3  (counts as 28, 29, 30)
// - Feb 29 (leap year): 2  (counts as 29, 30)
// - Day 31: 0  (31st doesn't exist in 30/360)
```

## Expression Evaluation

Amount expressions are evaluated using the [Flee](https://github.com/mparlak/Flee) library:

```yaml
# Examples of amount expressions
amountExpression: Principal * fixedRate.GetValue(valueDate) / 365
amountExpression: (Notional * fixedRate.GetValue(valueDate)) / 360 * DayFactor30360(valueDate)
amountExpression: InterestAccrued
```

### Available Variables

| Variable | Type | Description |
|----------|------|-------------|
| `valueDate` | DateTime | Current valuation date |
| `startDate` | DateTime | Account start date |
| Position names | decimal | Current position balances |
| Property names | decimal | Account properties |
| `fixedRate` | Wrapper | Value-dated property with `.GetValue(date)` |
| `rate` | Wrapper | Rate type with `.GetRate(date, amount)` |

### Available Functions

| Function | Description |
|----------|-------------|
| `DaysInYear(date)` | Returns 365 or 366 |
| `DayFactor30360(date)` | Returns 0, 1, 2, or 3 for 30/360 |
| `Abs(x)`, `Round(x, n)` | Math functions |

## Usage Example

```csharp
// Load account type from YAML
var accountType = AccountTypeLoader.Load("funding-taken.yaml");

// Load account instance
var account = AccountLoader.Load("funding-taken_123.yaml", accountType);

// Create valuation engine
var valuation = new AccountValuation(account, accountType, actionDate);

// Initialize positions to zero
valuation.InitAccount();

// Forecast to a specific date
var externalTransactions = new Dictionary<DateOnly, List<ExternalTransaction>>();
valuation.Forecast(toDate, externalTransactions);

// Access generated transactions
foreach (var txn in account.Transactions)
{
    Console.WriteLine($"{txn.ValueDate} {txn.TransactionType}: {txn.Amount}");
}
```

## Position Operations

Transactions affect positions through Debit/Credit operations:

| Operation | Effect |
|-----------|--------|
| `Debit` | Adds to position (`position += amount`) |
| `Credit` | Subtracts from position (`position -= amount`) |

This follows the CreditPlus VB6 convention where:
- Assets (LoanGiven): Debit increases the balance
- Liabilities (FundingTaken): Credit increases the balance

## Calendar Support

Business day adjustments are handled through calendars:

```csharp
// Single calendar
var calendar = new Calendar("UK", holidays);
var nextBizDay = calendar.GetNextBusinessDay(date);

// Composite calendar (multiple regions)
var composite = new CompositeCalendar(new[] { ukCalendar, usCalendar });
// A day is only a business day if ALL calendars agree
```

### Adjustment Types

| Type | Description |
|------|-------------|
| `NoAdjustment` | Use date as-is |
| `NextWorkingDay` | Move to next business day |
| `PreviousWorkingDay` | Move to previous business day |
| `ClosestWorkingDay` | Move to closest business day |
| `ModifiedFollowing` | Next, but stay in same month |

## Testing

The library includes reconciliation tests that compare output against CreditPlus extracted data:

```bash
dotnet test --filter "AllAccounts"
```

Current status: **23 of 36** account reconciliation tests passing.

## Project Structure

```
AccountServicing.Domain/
├── Configuration/          # Product definition classes
│   ├── AccountType.cs
│   ├── TransactionType.cs
│   ├── PositionType.cs
│   └── ...
├── Runtime/               # Account instance classes
│   ├── Account.cs
│   ├── AccountValuation.cs
│   ├── Schedule.cs
│   ├── DateUtility.cs
│   └── ...
└── README.md
```

## Dependencies

- [Flee](https://www.nuget.org/packages/Flee) - Expression evaluation
- [YamlDotNet](https://www.nuget.org/packages/YamlDotNet) - YAML serialization (tests only)
