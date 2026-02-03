# Core Banking Platform: Research Synthesis and Domain Design

> **Status**: Complete
> **Schema Version**: eng-schemas v2.0.0
> **Last Updated**: 2026-02-02

---

## Table of Contents

1. [Executive Summary](#1-executive-summary)
2. [Research Synthesis](#2-research-synthesis)
3. [Unified Domain Model](#3-unified-domain-model)
4. [Knowledge-Level Architecture](#4-knowledge-level-architecture)
5. [Technology Recommendations](#5-technology-recommendations)
6. [YAML Design Documents](#6-yaml-design-documents)
7. [Appendices](#7-appendices)

---

## 1. Executive Summary

### 1.1 Project Vision

Design a **configuration-driven core banking platform** capable of servicing diverse financial products through metadata-based product definitions rather than custom code. The platform implements Martin Fowler's Analysis Patterns, separating:

- **Knowledge Level**: Product configurations, posting rules, fee structures, schedules
- **Operational Level**: Account instances, transactions, balances, customer data

### 1.2 Scope

| Domain | Products |
|--------|----------|
| **Deposits** | Chequing, savings, fixed-term deposits, money market |
| **Credit** | Term loans, mortgages, credit cards, BNPL, lines of credit |
| **Liquidity** | Sweeps, notional/physical pooling, virtual accounts |
| **Fees & Billing** | Activity fees, recurring fees, consolidated billing, relationship pricing |
| **Investment** | Portfolio accounting, tax lots, corporate actions, performance measurement |

### 1.3 Key Design Principles

1. **Configuration over Code**: Financial products defined through YAML/JSON configuration
2. **Knowledge-Level Separation**: Clear distinction between product templates and instances
3. **Event-Driven Processing**: Posting rules triggered by business events
4. **Standards Alignment**: Compatible with BIAN service domains, ISO 20022 messaging
5. **Multi-Tenancy Ready**: Support for white-label and multi-tenant deployments

### 1.4 Research Summary

| Topic | Key Finding |
|-------|-------------|
| Analysis Patterns | Account-Transaction-Entry triad with posting rules at knowledge level |
| Reference Implementations | Position types + transaction types + scheduled transactions pattern |
| BIAN Framework | 15+ service domains mapped; coreless banking architecture |
| ISO 20022 | CAMT.052/053/054 for statements; Business Transaction Codes taxonomy |
| Deposit Products | Position types: current, accrued interest, holds; day count conventions |
| Credit Products | Amortization schedules, payment waterfalls, DPD delinquency buckets |
| Liquidity Management | Zero/target/threshold sweeps; notional vs physical pooling |
| Fees & Billing | Flat/percentage/tiered/volume calculations; waiver authority matrix |
| Investment Portfolio | Tax lot accounting, FIFO/LIFO/HIFO; TWR/MWR performance |
| Technology | Kotlin (8.6), PostgreSQL (8.5), Kubernetes (9.1) top scores |

---

## 2. Research Synthesis

### 2.1 Analysis Patterns Foundation

> Source: [01-analysis-patterns.md](research/01-analysis-patterns.md)

Martin Fowler's "Analysis Patterns" presents a comprehensive framework for modeling accounting systems. The patterns in Chapters 6-7 provide the architectural foundation for tracking value movement through interconnected accounts.

**Core Patterns:**

| Pattern | Description |
|---------|-------------|
| **Account** | Container holding entries; balance = net effect of all entries |
| **Entry** | Immutable change to account value (amount, whenCharged, whenBooked) |
| **Transaction** | Links entries ensuring sum = 0 (conservation principle) |
| **Posting Rule** | Automates entry creation from business events |
| **Knowledge Level** | Rules/configurations governing operational level behavior |

**Posting Rule Execution Strategies:**

| Strategy | Trigger | Best For |
|----------|---------|----------|
| Eager | Entry creation | Real-time; simple systems |
| Account-based | Account.process() | Daily batch; cyclic accounting |
| Backward-chained | Account.bringUpToDate() | Complex graphs; on-demand |

**Key YAML Configuration Pattern:**
```yaml
posting_rules:
  - name: "InterestAccrual"
    trigger_account_type: "CustomerDeposit"
    output_account_type: "AccruedInterest"
    calculation:
      type: "rate_table"
      day_count: "actual_365"
    execution: "account_based"
```

### 2.2 Reference Implementation Insights

> Source: [02-reference-implementations.md](research/02-reference-implementations.md)

**transaction-accounts (Python):**
- Pydantic models for metadata; SQLAlchemy for persistence
- Position types as named balance buckets with CREDIT/DEBIT/SET operations
- Tiered rates with date-effective configurations
- TriggeredTransaction for cascade events; ScheduledTransaction for time-based
- AccountValuation engine with scipy optimization for instalment solving

**transactrules-accounts (Java/TypeScript):**
- Spring Boot backend; Angular frontend
- Dynamic Groovy code generation from Mustache templates
- BusinessDayCalculator with holiday calendar support
- Kubernetes-native deployment (Minikube, GKE)

**Common Patterns Extracted:**
1. Position-Transaction Rule pattern
2. Schedule abstraction with business day adjustments
3. Expression evaluation for dynamic calculations
4. Value dating (action date vs value date)
5. Day-by-day lifecycle processing

### 2.3 BIAN Framework

> Source: [03-bian-framework.md](research/03-bian-framework.md)

BIAN (Banking Industry Architecture Network) provides a semantic framework with 300+ service domains organized into business areas.

**Relevant Service Domains:**

| Service Domain | Business Area | Mapping |
|----------------|---------------|---------|
| Current Account | Consumer Banking | bc_demand_deposits |
| Savings Account | Consumer Banking | bc_demand_deposits |
| Term Deposit | Consumer Banking | bc_term_deposits |
| Consumer Loan | Consumer Banking | bc_loan_management |
| Mortgage | Consumer Banking | bc_mortgage_servicing |
| Credit Card | Consumer Banking | bc_credit_card_management |
| Cash Management | Treasury | bc_liquidity_management |

**Coreless Banking Initiative:**
- API-based microservices replacing monolithic cores
- Participants: PNC, Citi, Wells Fargo, JPMorgan Chase, IBM, TCS, Temenos
- Focus on payments, customer offers, consumer loans

### 2.4 ISO 20022 Messaging

> Source: [04-iso20022-messaging.md](research/04-iso20022-messaging.md)

**Key Message Types:**

| Message | Purpose | Structure |
|---------|---------|-----------|
| camt.052 | Intraday account report | Group Header → Statement → Entry |
| camt.053 | End-of-day bank statement | Full hierarchical structure |
| camt.054 | Debit/credit notification | Real-time transaction alerts |
| pain.001 | Payment initiation | Customer to bank instructions |

**Business Transaction Codes (Domain/Family/SubFamily):**
```
PMNT (Payments)
├── ICDT (Issued Credit Transfers)
│   ├── ESCT (SEPA Credit Transfer)
│   └── XBCT (Cross-Border Credit Transfer)
├── RCDT (Received Credit Transfers)
└── IDDT (Issued Direct Debits)
```

### 2.5 Deposit Products

> Source: [05-deposit-products.md](research/05-deposit-products.md)

**Position Types for Deposits:**
- `CURRENT_BALANCE` - Principal/ledger balance
- `ACCRUED_INTEREST` - Interest earned, not capitalized (memo)
- `HOLD_AMOUNT` - Administrative/legal holds
- `AVAILABLE_BALANCE` - Current minus holds (derived)

**Interest Calculation:**

| Day Count | Formula | Usage |
|-----------|---------|-------|
| Actual/365 | days/365 × rate × balance | Consumer loans |
| Actual/360 | days/360 × rate × balance | Commercial (higher effective) |
| 30/360 | months×30/360 × rate × balance | Mortgages |

**Term Deposit Lifecycle:**
```
PENDING → ACTIVE → MATURING → [GRACE_PERIOD] → MATURED/ROLLED_OVER/CLOSED
```

### 2.6 Credit Products

> Source: [06-credit-products.md](research/06-credit-products.md)

**Amortization Methods:**

| Method | Description | Payment Pattern |
|--------|-------------|-----------------|
| Equal Payment (French) | Fixed total payment | Level payments |
| Equal Principal | Fixed principal + declining interest | Declining payments |
| Balloon | Interest-only then principal at end | Deferred principal |
| Revolving | Minimum payment on balance | Variable |

**Payment Waterfall (Standard):**
```
1. Past Due Fees
2. Past Due Interest
3. Past Due Principal
4. Current Fees
5. Current Interest
6. Current Principal
7. Prepayment to Principal
```

**Delinquency Buckets (DPD):**

| Bucket | Days Past Due | IFRS 9 Stage |
|--------|---------------|--------------|
| Current | 0 | Stage 1 |
| Bucket 1 | 1-29 | Stage 1 |
| Bucket 2 | 30-59 | Stage 2 |
| Bucket 3 | 60-89 | Stage 2 |
| Bucket 4 | 90-119 | Stage 3 |
| Bucket 5 | 120+ | Stage 3 (Charge-off) |

### 2.7 Liquidity Management

> Source: [07-liquidity-management.md](research/07-liquidity-management.md)

**Sweep Types:**

| Type | Behavior | Use Case |
|------|----------|----------|
| Zero-Balance | Transfer entire balance | Concentration |
| Target-Balance | Maintain specific balance | Operating accounts |
| Threshold | Transfer when crossing limits | Cash optimization |

**Notional vs Physical Pooling:**

| Aspect | Physical | Notional |
|--------|----------|----------|
| Fund Movement | Yes | No |
| Intercompany Loans | Created | Not required |
| Jurisdictions | Global | Limited (EU, some APAC) |
| Interest Calculation | On concentrated balance | On net position |

**Virtual Account Structure:**
```
Physical Account (123456789)
├── Virtual Account 123456789-001 (Customer A)
├── Virtual Account 123456789-002 (Customer B)
└── Virtual Account 123456789-003 (Project X)
```

### 2.8 Fees, Billing & Pricing

> Source: [08-fees-billing-pricing.md](research/08-fees-billing-pricing.md)

**Fee Calculation Methods:**

| Method | Example |
|--------|---------|
| Flat | $35 overdraft fee |
| Percentage | 3% foreign transaction fee |
| Tiered | Cumulative: 0-100 @ $0.10, 101-500 @ $0.08, 500+ @ $0.05 |
| Volume | All units at bracket rate: 0-100 @ $0.10, 101-500 @ $0.08 for ALL |

**Waiver Authority Matrix:**
```yaml
waiver_authority:
  - role: "agent"
    max_amount: 35.00
  - role: "supervisor"
    max_amount: 100.00
  - role: "manager"
    max_amount: null  # unlimited
```

**Relationship Pricing Tiers:**
- Gold: $20K+ combined balance → fee waivers, ATM rebates
- Platinum: $50K+ → wire waivers, rate bonuses
- Diamond: $100K+ → dedicated banker, premium rates

### 2.9 Investment Portfolio

> Source: [09-investment-portfolio.md](research/09-investment-portfolio.md)

**Investment vs Banking Positions:**

| Aspect | Banking | Investment |
|--------|---------|------------|
| Unit | Currency | Shares/Units |
| Valuation | Book value | Mark-to-market |
| Cost Tracking | Not applicable | Tax lots with cost basis |
| Direction | Always long | Long or short |

**Cost Basis Methods:**
- FIFO: First In, First Out
- LIFO: Last In, First Out
- HIFO: Highest In, First Out (tax optimization)
- Specific ID: Select specific lots
- Average Cost: Weighted average (mutual funds)

**Performance Measurement:**
- **TWR** (Time-Weighted Return): Eliminates cash flow impact; manager comparison
- **MWR** (Money-Weighted Return/IRR): Reflects actual investor experience

### 2.10 Technology Evaluation

> Source: [10-technology-evaluation.md](research/10-technology-evaluation.md)

**Language Evaluation Matrix:**

| Language | Type System | DSL Support | Ecosystem | Score |
|----------|-------------|-------------|-----------|-------|
| **Kotlin** | Excellent | Excellent | Strong | **8.6** |
| Java | Good | Good | Extensive | 8.2 |
| TypeScript | Good | Good | Extensive | 7.8 |
| Go | Limited | Limited | Strong | 7.5 |
| Rust | Excellent | Good | Growing | 7.4 |
| Python | Limited | Excellent | Extensive | 7.2 |

**Database Evaluation:**

| Technology | Event Sourcing | ACID | Score |
|------------|----------------|------|-------|
| **PostgreSQL** | With libraries | Yes | **8.5** |
| MongoDB | Yes | Yes (4.0+) | 8.3 |
| EventStoreDB | Native | Yes | 8.0 |

**Deployment Evaluation:**

| Platform | Multi-Tenancy | Scaling | Score |
|----------|---------------|---------|-------|
| **Kubernetes** | Excellent | Excellent | **9.1** |
| Cloud Functions | Good | Auto | 7.5 |

---

## 3. Unified Domain Model

### 3.1 Strategic Design Overview

**Domains (9 Total):**

| Domain | Type | Bounded Contexts |
|--------|------|------------------|
| Account Servicing | Core | Account Management, Transaction Processing, Balance Management |
| Product Configuration | Core | Product Catalog, Posting Rules, Fee/Interest Configuration |
| Deposit Products | Core | Demand Deposits, Term Deposits, Interest Processing |
| Credit Products | Core | Loan Management, Credit Cards, Mortgages, Delinquency |
| Liquidity Management | Core | Sweeps, Pooling, Virtual Accounts, Intercompany |
| Investment Portfolio | Core | Portfolio, Positions, Corporate Actions, Valuation, Performance |
| Fees & Billing | Supporting | Fee Assessment, Billing Cycles, Invoices, Relationship Pricing |
| Reporting | Supporting | Statements, Regulatory, Analytics |
| Customer/Payments | Generic | Onboarding, KYC, Payment Initiation/Execution |

See: [design/strategic-design.yaml](design/strategic-design.yaml) for complete specification (1,640 lines)

### 3.2 Tactical Design Overview

**Key Aggregates:**

| Aggregate | Root Entity | Key Value Objects |
|-----------|-------------|-------------------|
| Account | Account | AccountNumber, Balance, Position |
| ProductType | ProductType | PositionTypeConfig, InterestTier, FeeDefinition |
| Transaction | Transaction | Entry, Money, Quantity |
| PostingRule | PostingRule | TriggerCondition, EntryTemplate |
| SweepRule | SweepRule | SweepSchedule, Threshold |
| Portfolio | Portfolio | Benchmark, InvestmentPolicy |
| TaxLot | TaxLot | CostBasis, AcquisitionDate |

See: [design/tactical-design.yaml](design/tactical-design.yaml) for complete specification

### 3.3 Domain Services

| Service | Purpose |
|---------|---------|
| PostingRuleExecutor | Execute rules creating balanced entries |
| InterestCalculator | Accrual and capitalization calculations |
| AmortizationCalculator | Generate loan payment schedules |
| PaymentAllocator | Waterfall payment distribution |
| SweepExecutor | Execute sweep transfers |
| BalanceAggregator | Pool balance calculations |
| NAVCalculator | Portfolio net asset value |
| PerformanceCalculator | TWR/MWR calculations |

---

## 4. Knowledge-Level Architecture

### 4.1 Product Configuration Metamodel

```yaml
ProductType:
  id: string
  name: string
  category: DEPOSIT | CREDIT | INVESTMENT
  version: string
  status: DRAFT | ACTIVE | DEPRECATED

  position_types:
    - name: string
      label: string
      direction: CREDIT | DEBIT
      affects_available: boolean
      is_memo: boolean

  posting_rules:
    - name: string
      trigger_event: string
      entries:
        - debit_position: string
          credit_position: string
          amount_expression: string
      execution_strategy: EAGER | ACCOUNT_BASED | BACKWARD_CHAINED

  schedules:
    - name: string
      frequency: DAILY | MONTHLY | QUARTERLY | ANNUALLY
      business_day_adjustment: NEXT | PREVIOUS | CLOSEST | NONE
      generated_transaction: string
      amount_expression: string

  interest_config:
    rate_type: FIXED | VARIABLE | TIERED
    day_count: ACTUAL_365 | ACTUAL_360 | 30_360
    accrual_method: DAILY_BALANCE | AVERAGE_DAILY_BALANCE
    capitalization_frequency: DAILY | MONTHLY | AT_MATURITY

  fee_schedule:
    - fee_type: ACTIVITY | RECURRING | PENALTY
      calculation: FLAT | PERCENTAGE | TIERED
      amount_or_rate: decimal
      waiver_conditions: Expression[]
```

### 4.2 Posting Rule Specification

```yaml
PostingRule:
  id: string
  name: string
  product_type_ref: string

  trigger:
    event_type: TRANSACTION | SCHEDULE | BALANCE_THRESHOLD
    conditions:
      - field: string
        operator: EQ | GT | LT | IN
        value: any

  outputs:
    - debit_account_expression: string  # "account.positions['current']"
      credit_account_expression: string # "account.positions['accrued']"
      amount_expression: string         # "trigger.amount * rate_lookup(balance)"

  execution:
    strategy: EAGER | ACCOUNT_BASED | BACKWARD_CHAINED
    timing: IMMEDIATE | END_OF_DAY | ON_DEMAND

  reversibility:
    method: NEGATE_AMOUNT | CREATE_OPPOSITE
```

### 4.3 Schedule Framework

```yaml
Schedule:
  name: string
  frequency: DAILY | WEEKLY | MONTHLY | QUARTERLY | ANNUALLY

  timing:
    start_expression: "account.start_date"
    end_expression: "account.maturity_date"
    interval: 1

  business_day:
    adjustment: NEXT_WORKING | PREVIOUS_WORKING | CLOSEST | NONE
    calendar: string  # Holiday calendar reference

  execution:
    timing: START_OF_DAY | END_OF_DAY
    generated_transaction: string
    amount_expression: string
```

---

## 5. Technology Recommendations

Based on the evaluation framework, the following technology stack is recommended:

### 5.1 Language: Kotlin

**Score: 8.6/10**

- Excellent type system with sealed classes for domain modeling
- Superior DSL support for knowledge-level configuration
- Full Java interoperability and ecosystem access
- Strong IDE support (IntelliJ)
- Growing adoption in financial services (25%+ job growth 2024-2025)

### 5.2 Database: PostgreSQL

**Score: 8.5/10**

- ACID compliance for financial transactions
- Event sourcing support via Marten or custom implementation
- Mature, battle-tested in banking
- Strong JSON support for flexible configurations
- Excellent tooling and operational knowledge

### 5.3 Deployment: Kubernetes

**Score: 9.1/10**

- Industry standard for containerized workloads
- Namespace isolation for multi-tenancy
- Horizontal scaling for read models
- Robust deployment patterns (blue-green, canary)
- Extensive monitoring and observability ecosystem

### 5.4 Architecture Pattern

```
┌─────────────────────────────────────────────────────────────┐
│                    API Gateway (Kong/Envoy)                  │
├─────────────────────────────────────────────────────────────┤
│  Command Side (Write)  │  Query Side (Read)                 │
│  ┌─────────────────┐   │  ┌─────────────────┐               │
│  │ Account Service │   │  │ Balance Query   │               │
│  │ (Kotlin/Spring) │   │  │ Statement Query │               │
│  └────────┬────────┘   │  └────────┬────────┘               │
│           │            │           │                         │
│  ┌────────▼────────┐   │  ┌────────▼────────┐               │
│  │ Event Store     │───┼──│ Read Models     │               │
│  │ (PostgreSQL)    │   │  │ (PostgreSQL)    │               │
│  └─────────────────┘   │  └─────────────────┘               │
├─────────────────────────────────────────────────────────────┤
│                 Message Broker (Kafka)                       │
└─────────────────────────────────────────────────────────────┘
```

---

## 6. YAML Design Documents

The domain model is expressed in three YAML documents following [eng-schemas](https://github.com/FreeSideNomad/eng-schemas) v2.0.0:

### 6.1 Strategic Design

**File:** [design/strategic-design.yaml](design/strategic-design.yaml)

**Contents:**
- System declaration (sys_core_banking)
- 9 domains (6 core, 2 supporting, 2 generic)
- 31 bounded contexts with ubiquitous language glossaries
- 31 context mappings with relationship types

### 6.2 Tactical Design

**File:** [design/tactical-design.yaml](design/tactical-design.yaml)

**Contents:**
- 10 aggregates with consistency rules
- 24 entities with attributes and business methods
- 21 value objects with validation rules
- 10 repositories with query methods
- 11 domain services
- 22 commands and 30 domain events
- 12 enumerations

### 6.3 Domain Stories

**File:** [design/domain-stories.yaml](design/domain-stories.yaml)

**Contents (7 stories):**
1. Account Opening - Customer onboarding through activation
2. Deposit Transaction - Validation, holds, posting
3. Interest Accrual - Daily calculation and monthly capitalization
4. Loan Disbursement - Origination through funding
5. Loan Payment - Waterfall allocation
6. Sweep Execution - EOD liquidity concentration
7. Fee Assessment - Monthly calculation and collection

---

## 7. Appendices

### Appendix A: Consolidated Glossary

| Term | Definition | Source |
|------|------------|--------|
| Account | Container accumulating effects of transactions | Analysis Patterns |
| Entry | Immutable change to account position value | Analysis Patterns |
| Transaction | Links entries ensuring sum equals zero | Analysis Patterns |
| Posting Rule | Knowledge-level rule creating entries from events | Analysis Patterns |
| Knowledge Level | Configuration layer defining product behavior | Analysis Patterns |
| Operational Level | Runtime layer with account and transaction data | Analysis Patterns |
| Position | Balance bucket within an account | Reference Implementations |
| Position Type | Configuration for position behavior | Reference Implementations |
| Day Count Convention | Standard for calculating interest periods | Deposit Products |
| Amortization Schedule | Projected payment schedule for loans | Credit Products |
| Payment Waterfall | Priority order for payment allocation | Credit Products |
| DPD | Days Past Due - delinquency measure | Credit Products |
| Sweep | Automated fund transfer between accounts | Liquidity Management |
| Notional Pool | Balance aggregation without fund movement | Liquidity Management |
| Virtual Account | Sub-ledger for payment routing | Liquidity Management |
| Tax Lot | Shares acquired in single transaction | Investment Portfolio |
| NAV | Net Asset Value of portfolio | Investment Portfolio |
| TWR | Time-Weighted Return | Investment Portfolio |
| BTC | Business Transaction Code (ISO 20022) | ISO 20022 |
| CAMT | Cash Management messages | ISO 20022 |

### Appendix B: Open Questions

**Architecture:**
1. Optimal granularity for posting rules?
2. Product versioning and migration strategy?
3. Eventual consistency handling across bounded contexts?

**Products:**
4. Multi-currency lending with FX conversion?
5. Islamic finance product variants?
6. Promotional rate period transitions?

**Integration:**
7. Real-time vs batch for regulatory reporting?
8. Multi-bank sweep coordination?
9. FIX protocol priority for investment integration?

**Technology:**
10. Event store partitioning strategy?
11. Read model refresh latency requirements?
12. AI/ML integration for credit decisions?

### Appendix C: Sources and References

**Books:**
- Fowler, M. (1996). *Analysis Patterns: Reusable Object Models*
- Evans, E. (2003). *Domain-Driven Design*

**Standards:**
- [BIAN Framework](https://bian.org/)
- [ISO 20022](https://www.iso20022.org/)

**Open Source:**
- [FreeSideNomad/transaction-accounts](https://github.com/FreeSideNomad/transaction-accounts)
- [igormusich/transactrules-accounts](https://github.com/igormusich/transactrules-accounts)
- [Apache Fineract](https://fineract.apache.org/)
- [eng-schemas](https://github.com/FreeSideNomad/eng-schemas)

**Commercial References:**
- [Thought Machine Vault](https://www.thoughtmachine.net/vault-core)
- [Temenos Transact](https://www.temenos.com/)
- [Mambu](https://www.mambu.com/)

---

*This document synthesizes findings from all 10 research topics. Individual research files in `docs/research/` contain full details and additional YAML samples.*
