# NGCP - Next Generation CreditPlus

A modern .NET reimplementation of the CreditPlus treasury and lending system.

## Overview

NGCP is a domain-driven design (DDD) implementation of financial account servicing, providing:

- **Account Valuation Engine** - Calculate interest accruals, process scheduled transactions, maintain position balances
- **Multi-product Support** - Loans, funding, swaps, and fee accounts
- **Day Count Conventions** - Actual/365, Actual/360, 30/360, Actual/Actual
- **Business Day Calendars** - Holiday handling with composite calendar support
- **Expression Evaluation** - Dynamic calculations using Flee expression engine

## Architecture

```
ngcp/
├── src/
│   ├── BoundedContexts/
│   │   └── AccountServicing/
│   │       ├── AccountServicing.Domain/      # Core domain models
│   │       └── AccountServicing.Application/ # Application services
│   └── Host/
│       └── NGCP.AppHost/                     # .NET Aspire host
└── tests/
    └── BoundedContexts/
        └── AccountServicing.Domain.Tests/    # Domain tests + reconciliation
```

## Bounded Contexts

### AccountServicing

Core financial account processing including:

| Component | Description |
|-----------|-------------|
| **Configuration** | Product definitions (AccountType, TransactionType, ScheduleType) |
| **Runtime** | Account instances, valuation engine, calendars |
| **Expression Evaluation** | Dynamic amount calculations |

See [AccountServicing.Domain README](src/BoundedContexts/AccountServicing/AccountServicing.Domain/README.md) for details.

## Supported Account Types

| Type | Description |
|------|-------------|
| `FundingTaken` | Borrowing/liability accounts |
| `FundingTakenSyndicated` | Syndicated loan facilities |
| `LoanGiven` | Lending/asset accounts |
| `SwapTaken` | Interest rate swap (pay leg) |
| `SwapGiven` | Interest rate swap (receive leg) |
| `FeeIncome` | Fee income accruals |
| `FeeExpense` | Fee expense accruals |

## Getting Started

### Prerequisites

- .NET 10.0 SDK
- (Optional) .NET Aspire workload for orchestration

### Build

```bash
dotnet build
```

### Test

```bash
# Run all tests
dotnet test

# Run reconciliation tests only
dotnet test --filter "AllAccounts"
```

### Reconciliation Status

The reconciliation tests compare ngcp output against extracted CreditPlus data:

| Status | Count |
|--------|-------|
| Passing | 23 |
| Failing | 13 |
| Total | 36 |

## Key Features

### Position Operations

```csharp
// Transactions affect positions via Debit/Credit
position.ApplyOperation(TransactionOperation.Debit, amount);   // Adds
position.ApplyOperation(TransactionOperation.Credit, amount);  // Subtracts
```

### Day Count Conventions

```csharp
// 30/360: Each month = 30 days
var factor = DateUtility.DayFactor30360(valueDate);
// Returns: 0 (day 31), 1 (normal), 2 (Feb 29), 3 (Feb 28 non-leap)

// Actual/Actual
var daysInYear = DateUtility.DaysInYear(valueDate); // 365 or 366
```

### Expression Evaluation

```yaml
# Amount expressions in YAML
amountExpression: Principal * fixedRate.GetValue(valueDate) / 365
amountExpression: (Notional * rate.GetRate(valueDate)) / 360 * DayFactor30360(valueDate)
```

### Calendar Support

```csharp
// Composite calendar for multi-region operations
var calendar = new CompositeCalendar(new[] { ukCalendar, usCalendar });
var nextBizDay = calendar.GetNextBusinessDay(date);
```

## Development

### Project Structure

- **Domain** - Pure domain logic, no external dependencies
- **Application** - Use cases, orchestration
- **Tests** - Unit tests + CreditPlus reconciliation tests

### Adding a New Account Type

1. Create YAML definition in `tests/.../Helpers/AccountTypes/`
2. Extract sample accounts using Python extractor
3. Add to reconciliation test suite
4. Implement any missing transaction types

## License

Proprietary - FreeSide Nomad

## Related

- [CreditPlus VB6](../cplus) - Legacy reference implementation
- [Python Extractors](../cplus/tools) - Data extraction from CreditPlus database
