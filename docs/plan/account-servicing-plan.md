# Account Servicing Implementation Plan

> **Status**: ACTIVE
> **Created**: 2026-02-03
> **Phase**: 1 - Feature Parity with transaction-accounts
> **Reference**: [transaction-accounts](https://github.com/igormusic/transaction-accounts)

## Overview

This plan outlines the implementation of the Account Servicing bounded context, achieving feature parity with the Python `transaction-accounts` library. The implementation follows the designs in:
- [core-library-design.md](../design/core-library-design.md)
- [solution-structure-design.md](../design/solution-structure-design.md)

## Phases

| Phase | Description | Status |
|-------|-------------|--------|
| **1** | Feature Parity | In Progress |
| **2** | Configuration UI | Planned |
| **3** | Account Persistence & Batch Processing | Planned |

## Phase 1: Feature Parity

### Goals

1. Implement all domain types from `transaction-accounts`
2. Support YAML-based product configuration
3. Enable account forecasting with scheduled/triggered transactions
4. Solve instalments for loan products
5. Achieve test coverage matching reference implementation

### Epics

| Epic | Description | Priority | Status |
|------|-------------|----------|--------|
| [E01: Core Primitives](../epics/e01-core-primitives/e01-core-primitives.md) | Value types: Money, RateTier, enums | P0 | Not Started |
| [E02: Configuration Model](../epics/e02-configuration-model/e02-configuration-model.md) | Knowledge-level types: AccountType, TransactionType, etc. | P0 | Not Started |
| [E03: Runtime Model](../epics/e03-runtime-model/e03-runtime-model.md) | Operational-level types: Account, Position, Transaction | P0 | Not Started |
| [E04: Expression Engine](../epics/e04-expression-engine/e04-expression-engine.md) | Flee integration with banking functions | P0 | Not Started |
| [E05: Account Valuation](../epics/e05-account-valuation/e05-account-valuation.md) | Forecasting and transaction processing | P0 | Not Started |
| [E06: Calendar System](../epics/e06-calendar-system/e06-calendar-system.md) | Business day calculations | P1 | Not Started |
| [E07: Amortization Solver](../epics/e07-amortization-solver/e07-amortization-solver.md) | Brent's method for instalment solving | P1 | Not Started |
| [E08: Serialization](../epics/e08-serialization/e08-serialization.md) | YAML configuration loading | P0 | Not Started |

### Dependency Graph

```
E01: Core Primitives
        │
        ▼
E02: Configuration Model ◄─── E08: Serialization
        │
        ▼
E03: Runtime Model ◄───────── E06: Calendar System
        │
        ▼
E04: Expression Engine
        │
        ▼
E05: Account Valuation ◄───── E07: Amortization Solver
```

### Implementation Order

See [execution-plan.md](execution-plan.md) for detailed parallel execution strategy.

**Wave Summary (23 working days / ~5 weeks):**

| Wave | Days | Epics | Parallel Streams |
|------|------|-------|------------------|
| 1 | 1-3 | E01 (Primitives) | 2 |
| 2 | 4-8 | E02 (Configuration) + E06 (Calendar) + E07 (Solver) | 3 |
| 3 | 9-12 | E03 (Runtime) + E08 (Serialization) | 2 |
| 4 | 13-15 | E04 (Expression Engine) | 2 |
| 5 | 16-20 | E05 (Valuation) + Integration | 2 |
| 6 | 21-23 | Hardening + Coverage Gaps | 3 |

**Coverage Requirements:** 80% line coverage, 80% branch coverage (enforced by CI)

### Success Criteria

- [ ] All unit tests pass (matching Python test coverage)
- [ ] Savings account forecast produces identical results to Python
- [ ] Loan account with instalment solving produces identical results
- [ ] YAML configurations from reference repo load successfully
- [ ] Architecture tests enforce dependency rules

---

## Future Phases (To Be Elaborated)

### Phase 2: Configuration UI

- Web UI for creating/editing AccountType configurations
- Sample account creation for testing
- Transaction posting simulation
- Time progression (simulate day ends)
- Visual transaction trace display

### Phase 3: Account Persistence & Batch Processing

- Marten-based account persistence
- Event sourcing for account state
- Batch end-of-day processing
- PGMQ command/event integration
- Multi-tenancy support

---

## Project Structure

```
docs/
├── plan/
│   └── account-servicing-plan.md           # This file
├── epics/
│   ├── e01-core-primitives/
│   │   ├── e01-core-primitives.md
│   │   └── features/
│   │       ├── f01-money-type/             # 4 user stories
│   │       ├── f02-rate-tier/              # 2 user stories
│   │       ├── f03-day-count-conventions/  # 2 user stories
│   │       ├── f04-schedule-enums/         # 4 user stories
│   │       └── f05-transaction-enums/      # 2 user stories
│   │
│   ├── e02-configuration-model/
│   │   ├── e02-configuration-model.md
│   │   └── features/
│   │       ├── f01-position-type/          # 1 user story
│   │       ├── f02-transaction-type/       # 2 user stories
│   │       ├── f03-rate-type/              # 3 user stories
│   │       ├── f04-schedule-type/          # 1 user story
│   │       ├── f05-scheduled-transaction/  # 1 user story
│   │       ├── f06-triggered-transaction/  # 1 user story
│   │       ├── f07-property-type/          # 1 user story
│   │       ├── f08-date-type/              # 1 user story
│   │       ├── f09-instalment-type/        # 1 user story
│   │       └── f10-account-type/           # 2 user stories
│   │
│   ├── e03-runtime-model/
│   │   ├── e03-runtime-model.md
│   │   └── features/
│   │       ├── f01-position/               # 1 user story
│   │       ├── f02-transaction/            # 1 user story
│   │       ├── f03-schedule/               # 1 user story
│   │       ├── f04-property-value/         # 1 user story
│   │       └── f05-account/                # 2 user stories
│   │
│   ├── e04-expression-engine/
│   │   ├── e04-expression-engine.md
│   │   └── features/
│   │       ├── f01-expression-engine-interface/  # 1 user story
│   │       ├── f02-flee-implementation/          # 1 user story
│   │       └── f03-banking-functions/            # 1 user story
│   │
│   ├── e05-account-valuation/
│   │   ├── e05-account-valuation.md
│   │   └── features/
│   │       ├── f01-day-processing/         # 1 user story
│   │       ├── f02-forecasting/            # 1 user story
│   │       └── f03-transaction-tracing/    # 1 user story
│   │
│   ├── e06-calendar-system/
│   │   ├── e06-calendar-system.md
│   │   └── features/
│   │       └── f01-calendar/               # 1 user story
│   │
│   ├── e07-amortization-solver/
│   │   ├── e07-amortization-solver.md
│   │   └── features/
│   │       └── f01-brent-solver/           # 1 user story
│   │
│   └── e08-serialization/
│       ├── e08-serialization.md
│       └── features/
│           └── f01-yaml-loader/            # 1 user story
│
└── design/
    ├── core-library-design.md
    └── solution-structure-design.md
```

## Summary Statistics

| Category | Count |
|----------|-------|
| Epics | 8 |
| Features | 27 |
| User Stories | ~40 |
| Estimated Story Points | ~75 |

---

*Last Updated: 2026-02-03*
