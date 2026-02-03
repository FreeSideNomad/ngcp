# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This repository contains research on designing a **configuration-driven core banking platform**. The design principles are based on **knowledge-level modeling** as described in Martin Fowler's "Analysis Patterns: Reusable Object Models".

### Research Scope

The platform should support servicing of:
- **Deposit Accounts**: Chequing, savings, fixed-term deposits
- **Credit Products**: Term loans, mortgages, credit cards
- **Liquidity Management**: Sweeps, notional balance pooling, virtual account management
- **Fees & Billing**: Activity fees, recurring fees, consolidated billing
- **Pricing**: Product pricing, product bundling
- **Investment**: Portfolio accounting

### Reference Implementation (MANDATORY)

**Primary Reference**: https://github.com/igormusic/transaction-accounts

This is the **authoritative source** for domain model structure. All implementation MUST follow this reference exactly.

#### STRICT RULES - DO NOT VIOLATE

1. **DO NOT invent new classes, enums, or properties** that don't exist in the reference
2. **DO NOT rename classes** (e.g., `PositionRule` must stay `PositionRule`, not `TransactionRule`)
3. **DO NOT add complexity** beyond what the reference implements
4. **DO NOT apply generic DDD patterns** (aggregates, entities, value objects) unless they exist in reference
5. **ALWAYS fetch and read** the reference source code before implementing any domain model
6. **MATCH the structure exactly** - same property names, same types, same relationships

#### Reference Model Structure (metadata.py - Configuration/Knowledge Level)

**Enums:**
- `TransactionOperation`: CREDIT, DEBIT, SET
- `DataType`: DECIMAL, STRING, BOOLEAN
- `ScheduleEndType`: NO_END, END_REPEATS, END_DATE
- `BusinessDayAdjustment`: NO_ADJUSTMENT, NEXT_WORKING_DAY, PREVIOUS_WORKING_DAY, CLOSEST_WORKING_DAY
- `ScheduleFrequency`: DAILY, MONTHLY
- `ScheduledTransactionTiming`: START_OF_DAY, END_OF_DAY

**Models:**
- `PositionType`: name, label
- `DateType`: name, label, required
- `RateTier`: from_amount, to_amount, rate
- `RateType`: name, label, rate_tiers (Dict)
- `PositionRule`: operation (TransactionOperation), position_type_name
- `TransactionType`: name, label, position_rules (List), maximum_precision
- `ScheduleType`: name, label, frequency, end_type, business_day_adjustment, interval_expression, start_date_expression, end_date_expression, number_of_repeats_expression, editable
- `ScheduledTransaction`: schedule_name, timing, generated_transaction_type, amount_expression
- `TriggeredTransaction`: trigger_transaction_type_name, generated_transaction_type, amount_expression
- `PropertyType`: name, label, data_type, required, value_dated
- `InstalmentType`: name, label, timing, schedule_name, transaction_type, property_name, solve_for_zero_position, solve_for_date
- `AccountType`: Contains collections of all above types

#### Reference Model Structure (runtime.py - Operational Level)

**Models:**
- `Position`: amount (Decimal, default 0)
- `Transaction`: amount, action_date, value_date, transaction_type, system_generated
- `Schedule`: start_date, end_date, frequency, interval, number_of_repeats, adjustment, end_type, include_dates, exclude_dates, cached_dates
- `ExternalTransaction`: transaction_type_name, amount, value_date
- `PropertyValue`: value (Dict[date, Any]) - supports value-dated properties
- `Instalment`: amount, is_fixed
- `Account`: start_date, account_type_name, positions, value_dated_properties, properties, dates, schedules, transactions, instalments
- `TransactionDifference`: amount, value_date, transaction_type, original, new
- `AccountValuation`: account, account_type, action_date, trace, trace_list (with forecast methods)
- `Calendar`: name, is_default, holidays, holidays_map

#### C# Implementation Guidelines

When translating Python to C#:
- Python `str` → C# `string`
- Python `Decimal` → C# `decimal`
- Python `date` → C# `DateOnly`
- Python `bool` → C# `bool`
- Python `Dict[K, V]` → C# `Dictionary<K, V>`
- Python `List[T]` → C# `List<T>` or `IReadOnlyList<T>`
- Python `Optional[T]` → C# `T?`
- Python enums → C# enums with same values
- Python Pydantic models → C# records or classes
- Keep property names in PascalCase but **same semantic meaning**

### Secondary Reference

- https://github.com/igormusic/transactrules-accounts (for additional patterns if needed)

## Repository Structure

```
source/           # Reference materials and source documents
  analysis-patterns.md   # Martin Fowler's Analysis Patterns book content
docs/             # Research documentation (to be created)
  research-proposal.md   # Main research proposal
```

## Key Concepts

### Knowledge-Level Modeling
From Analysis Patterns Chapter 6 (Inventory and Accounting):
- **Accounts**: Containers that accumulate effects of transactions
- **Transactions/Entries**: Record value changes in accounts
- **Posting Rules**: Define how business events create entries (knowledge level)
- **Summary Accounts**: Aggregate balances from detail accounts
- **Memo Accounts**: Track non-monetary quantities

The core design principle separates:
- **Operational Level**: Actual account instances and transactions
- **Knowledge Level**: Rules and configurations that define product behavior

## Research Approach

This research is **language-agnostic** - focus on domain modeling and architecture patterns rather than implementation technology. Implementation language will be decided based on criteria defined later.

## Working Guidelines

### Domain Model Implementation (CRITICAL)

1. **Before implementing ANY domain model:**
   - Fetch the corresponding file from https://github.com/igormusic/transaction-accounts
   - Read and understand the exact structure
   - List all classes, enums, properties, and methods
   - Implement ONLY what exists in the reference

2. **When implementing:**
   - Match class names exactly (translated to PascalCase)
   - Match property names exactly (translated to PascalCase)
   - Match enum values exactly (translated to PascalCase)
   - Do NOT add properties, methods, or behaviors not in reference
   - Do NOT create "helper" or "utility" classes not in reference

3. **Forbidden actions:**
   - Creating `TransactionCategory`, `PositionCategory`, or similar invented enums
   - Renaming `PositionRule` to `TransactionRule` or similar
   - Adding `Status` enums to runtime models
   - Adding `Entry` tracking to transactions
   - Creating complex aggregates with lifecycle methods
   - Over-engineering simple models

### Research Guidelines

- When researching, conduct comprehensive web searches for: products, systems, research papers, and industry standards relevant to core banking design
- Document findings with clear references to sources
- Maintain separation between conceptual models and implementation details
- Cross-reference patterns from Analysis Patterns book when applicable
- **Gap analysis in docs/lending-objects/ is for documentation only - do not implement unless explicitly requested**
