# Analysis Patterns Foundation

## Summary

Martin Fowler's "Analysis Patterns: Reusable Object Models" presents a comprehensive framework for modeling accounting and inventory systems. The patterns in Chapters 6 and 7 provide a fundamental architecture for tracking the movement of value (money, goods, or any quantifiable resource) through a system of interconnected accounts. The core insight is that accounting systems can be transformed from passive recording mechanisms into active, self-managing networks through the use of posting rules.

The accounting model consists of several key concepts: **Accounts** that hold collections of **Entries**, **Transactions** that link entries together to ensure conservation (nothing is created or destroyed, only moved), and **Posting Rules** that automate the creation of derived entries. A critical architectural distinction is made between the **Knowledge Level** (which defines the rules and configurations) and the **Operational Level** (which records day-to-day transactions). This separation enables highly configurable systems where business rules can be changed without code modifications.

The patterns support sophisticated scenarios including multi-currency operations, memo accounts for tracking non-real values, and complex hierarchical account structures. The posting rule execution strategies (eager, account-based, and backward-chained) provide flexibility in when and how calculations are performed, allowing optimization for different use cases from real-time processing to batch operations.

## Research Questions Addressed

### 1. How do Account, Transaction, and Entry patterns relate?

**Finding:** The three patterns form a tightly coupled triad that embodies the principle of double-entry bookkeeping:

- **Account**: A container that holds a collection of entries and provides a derived balance. The balance represents the net effect of all entries. Accounts maintain a complete history of all changes.

- **Entry**: Represents a single change to an account's value. Each entry has:
  - An amount (positive for deposit, negative for withdrawal)
  - A charged date (when the event occurred)
  - A booked date (when the entry was recorded)

- **Transaction**: Links two or more entries together, ensuring that the sum of all entries equals zero (conservation principle). This prevents "leaks" in the system where value could be created or destroyed.

**Relationship Diagram:**
```
Account 1 ----* Entry *----1 Transaction
         holds         linked by
```

A two-legged transaction moves an amount from one account to another. A multilegged transaction allows entries in several accounts as long as the transaction balances overall.

### 2. What are the different posting rule execution strategies?

**Finding:** Fowler identifies four execution strategies with distinct trade-offs:

| Strategy | Trigger | Characteristics | Best For |
|----------|---------|-----------------|----------|
| **Eager Firing** | Entry creation | Immediate calculation; errors found quickly; no timing flexibility | Simple systems; real-time requirements |
| **Account-based Firing** | Account.process() | Batch processing; account tracks unprocessed entries; must process in correct order | Cyclic accounting; daily batch runs |
| **Posting-rule-based Firing** | PostingRule.fire() | Similar to account-based but rule manages tracking | Specific rule control |
| **Backward-chained Firing** | Account.bringUpToDate() | Lazy evaluation; recursive updates; most flexible | Complex account graphs; on-demand calculations |

**Implementation Detail:** Account-based firing requires tracking which entries have been processed. This can be done by:
- Maintaining a separate collection for unprocessed entries
- Recording the last processed entry
- Recording the timepoint of last processing and filtering by booked date

### 3. How does the knowledge level separate product configuration from runtime?

**Finding:** The knowledge/operational level separation is a fundamental architectural pattern:

**Knowledge Level (Configuration):**
- Defines rules that govern the operational level
- Contains account types, posting rules templates, accounting practices
- Changes infrequently; requires careful testing
- Examples: "Federal tax posting rule", "Evening rate table"

**Operational Level (Runtime):**
- Records day-to-day transactions
- Contains actual accounts, entries, transactions
- Changes frequently
- Examples: "John's checking account", "$100 withdrawal on Jan 1"

**Key Relationships:**
```
Knowledge Level:
  AccountType 1----* PostingRule *----1 AccountType
     (trigger)                          (output)
        |                                   |
        | constrains                        | constrains
        v                                   v
Operational Level:
  Account 1----* Entry *----1 Account
```

**Modeling Principle:** "Explicitly divide a model into operational and knowledge levels. Instances in the knowledge level govern the configuration of instances in the operational level."

### 4. What patterns support multi-currency and multi-ledger scenarios?

**Finding:** Several patterns address these scenarios:

**Multi-Currency Support:**
- Entries can have quantities in different units (USD, EUR, minutes, tons)
- Transform posting rules convert between units (e.g., minutes to USD)
- Specialized account models can add currency tracking
- Balance calculations must handle unit compatibility

**Multi-Ledger Support:**
- **Summary Accounts**: Group accounts hierarchically for aggregated reporting
- **Accounting Practice**: Groups posting rules for different customer types or products
- **Accounting Practice Types**: Allow multiple independent practice configurations per customer
- **Corresponding Accounts**: Handle the same asset viewed from different perspectives (e.g., my view of my bank account vs. bank's view)

**Memo Accounts:** Track values that don't represent real money (tax liability estimates, accruals) without affecting the balance of real accounts.

## Key Findings

### Account Pattern

**Definition:** An account is similar to a quantity attribute, with an added entry for every change to its value. The balance represents the current value and is the net effect of all entries.

**Key Properties:**
- Balance (derived from entries)
- Entries collection (immutable history)
- Subject (what the account tracks)

**Account Types:**
1. **Detail Account**: Receives direct entries
2. **Summary Account**: Derives entries from component accounts (composite pattern)
3. **Memo Account**: Tracks non-real values; excluded from transaction balancing

**Balance Sheet vs. Income Statement:**
- **Asset/Liability Accounts** (Balance Sheet): Reflect what you have/owe
- **Income/Expense Accounts** (Income Statement): Classify where things come from/go to

```yaml
# Account Type Configuration Example
account_types:
  - name: "Asset"
    category: "balance_sheet"
    normal_balance: "debit"
    subtypes:
      - name: "Cash"
      - name: "Receivables"
  - name: "Liability"
    category: "balance_sheet"
    normal_balance: "credit"
  - name: "Income"
    category: "income_statement"
    normal_balance: "credit"
  - name: "Expense"
    category: "income_statement"
    normal_balance: "debit"
```

### Transaction and Entry Patterns

**Entry Properties:**
- `amount`: Quantity (positive = deposit, negative = withdrawal)
- `whenCharged`: When the event occurred
- `whenBooked`: When recorded in the system
- `account`: The account affected

**Transaction Constraints:**
- Sum of all entry amounts must equal zero
- Entries cannot be created without a transaction
- Transaction cannot exist without entries (mutual mandatory relationship)

**Two-Legged vs. Multilegged:**
```
Two-Legged:
  From Account -> -$100
  To Account   -> +$100

Multilegged:
  Source 1     -> -$3000
  Source 2     -> -$2000
  Destination  -> +$5000
```

### Posting Rules Pattern

**Purpose:** Automate the creation of entries based on events in trigger accounts.

**Core Components:**
1. **Trigger Account**: The account that, when an entry is made, activates the rule
2. **Output Account(s)**: Where new entries are created
3. **Calculation Method**: Determines the amount of the new entry

**Method Implementations (Individual Instance Method Pattern):**
1. **Singleton Class**: Subclass for each posting rule instance
2. **Strategy Pattern**: Delegate calculation to method object
3. **Internal Case Statement**: Switch on rule identifier
4. **Parameterized Method**: Configuration through properties
5. **Interpreter**: Parse and execute a simple calculation language

**Critical Property - Reversibility:** Posting rules must be reversible. Two entries that are identical but opposite must completely cancel each other out.

```yaml
# Posting Rule Configuration Example
posting_rules:
  - name: "TaxLiability"
    trigger_account_type: "FeeIncome"
    output_account_type: "TaxLiability"
    calculation:
      type: "percentage"
      rate: 0.45
    execution: "eager"

  - name: "GraduatedTax"
    trigger_account_type: "GrossIncome"
    output_account_type: "TaxLiability"
    calculation:
      type: "rate_table"
      brackets:
        - threshold: 300
          rate: 0.00
        - threshold: 2800
          rate: 0.20
        - threshold: null  # unlimited
          rate: 0.40
```

### Knowledge-Level Modeling

**Account Types Pattern:**
```
AccountType defines:
  - Name
  - Category (asset, liability, income, expense)
  - Normal balance (debit/credit)
  - Associated posting rules
  - Validation rules
```

**Accounting Practice Pattern:**
- Groups posting rules into logical collections
- Assigned to customers/employees
- Allows different billing/processing rules per customer type
- Can share posting rules across practices

```yaml
# Accounting Practice Configuration
accounting_practices:
  - name: "ResidentialBilling"
    posting_rules:
      - "DayEveningSplit"
      - "DayCharging"
      - "EveningCharging"
      - "TaxCalculation"

  - name: "CommercialBilling"
    posting_rules:
      - "FlatRateCharging"
      - "VolumeDiscount"
      - "TaxCalculation"
```

### Multi-Currency Support

**Transform Posting Rules:**
- Accept entries in one unit (e.g., minutes)
- Produce entries in another unit (e.g., USD)
- Use rate tables for conversion

**Rate Table Pattern:**
```yaml
rate_tables:
  - name: "DayCallRates"
    input_unit: "minutes"
    output_unit: "USD"
    brackets:
      - up_to: 1
        rate: 0.98
      - up_to: null
        rate: 0.30

  - name: "EveningCallRates"
    input_unit: "minutes"
    output_unit: "USD"
    brackets:
      - up_to: 1
        rate: 0.70
      - up_to: 21
        rate: 0.20
      - up_to: null
        rate: 0.12
```

## Domain Model Elements

### Entities

| Entity | Identity | Responsibilities |
|--------|----------|------------------|
| **Account** | Natural key (owner + type) | Holds entries, provides balance, subject of posting rules |
| **Transaction** | System-generated ID | Links entries, ensures conservation |
| **PostingRule** | Name + version | Defines automated entry creation |
| **AccountingPractice** | Name | Groups posting rules for a use case |
| **Customer/Party** | Business identifier | Owner of accounts |

### Value Objects

| Value Object | Properties | Invariants |
|--------------|------------|------------|
| **Entry** | amount, whenCharged, whenBooked | Immutable once created |
| **Quantity** | amount, unit | Unit compatibility for operations |
| **Money** | amount, currency | Extends Quantity |
| **TimePeriod** | start, end | start <= end |
| **RateTable** | brackets[] | Brackets must be ordered, non-overlapping |

### Aggregates

```
Account Aggregate:
  - Account (root)
    - Entry (contained)
    - AccountFilter (service)

Transaction Aggregate:
  - Transaction (root)
    - Entry references (shared with Account)
    - Creator (PostingRule reference)
    - Sources (Entry references)

AccountingPractice Aggregate:
  - AccountingPractice (root)
    - PostingRule references
    - AccountType references
```

### Domain Services

| Service | Responsibility |
|---------|----------------|
| **AccountProcessingService** | Coordinates posting rule execution |
| **TransactionFactory** | Creates valid transactions with balanced entries |
| **BalanceCalculator** | Computes balances with filtering |
| **ReconciliationService** | Matches corresponding accounts |

## Patterns Identified

### Structural Patterns

1. **Composite Pattern** (Summary Account)
   - Summary accounts contain other accounts
   - Entries derived recursively from components

2. **Observer Pattern** (Eager Firing)
   - Posting rules observe trigger accounts
   - Automatically fire on entry creation

3. **Strategy Pattern** (Calculation Methods)
   - Posting rules delegate calculation to method objects
   - Allows runtime configuration of algorithms

4. **Template Method** (EachEntryPostingRule)
   - Abstract `processAccount` defines skeleton
   - Subclasses implement `processEntry`

### Behavioral Patterns

1. **Event Sourcing** (Entry as Event)
   - Entries are immutable facts
   - State derived from entry history
   - Natural fit with domain events

2. **Chain of Responsibility** (Backward Chaining)
   - Accounts bring predecessors up to date recursively
   - Processing flows through account graph

3. **Command Pattern** (Transaction as Command)
   - Transaction encapsulates a balanced set of changes
   - Can be validated, logged, reversed

### Architectural Patterns

1. **Knowledge Level / Type Object**
   - Separate configuration from runtime data
   - AccountType governs Account behavior

2. **Specification Pattern** (Account Filter)
   - Encapsulate entry selection criteria
   - Reusable across queries

## Sample YAML Configurations

### Complete Accounting System Configuration

```yaml
# accounting-system.yaml
version: "1.0"
name: "TelecommunicationsBilling"

# Knowledge Level: Account Types
account_types:
  # Input Accounts
  - name: "Network"
    category: "asset"
    unit: "minutes"
    description: "Raw call data from network"

  - name: "BasicTime"
    category: "asset"
    unit: "minutes"
    description: "Unclassified call minutes"

  - name: "DayTime"
    category: "asset"
    unit: "minutes"
    description: "Daytime call minutes"

  - name: "EveningTime"
    category: "asset"
    unit: "minutes"
    description: "Evening call minutes"

  # Output Accounts
  - name: "NetworkIncome"
    category: "income"
    unit: "USD"

  - name: "Activity"
    category: "asset"
    unit: "USD"
    description: "Charged amounts before tax"

  - name: "TaxLiability"
    category: "liability"
    unit: "USD"
    description: "Tax owed"

# Knowledge Level: Posting Rules
posting_rules:
  - name: "DayEveningSplit"
    type: "split"
    trigger: "BasicTime"
    outputs:
      day: "DayTime"
      evening: "EveningTime"
    condition:
      field: "whenCharged.time"
      day_range: ["07:00", "19:00"]
    execution_strategy: "account_based"

  - name: "DayCharging"
    type: "transform"
    trigger: "DayTime"
    outputs:
      time_return: "Network"
      charge: "Activity"
    calculation:
      type: "rate_table"
      reference: "DayCallRates"
    execution_strategy: "account_based"

  - name: "EveningCharging"
    type: "transform"
    trigger: "EveningTime"
    outputs:
      time_return: "Network"
      charge: "Activity"
    calculation:
      type: "rate_table"
      reference: "EveningCallRates"
    execution_strategy: "account_based"

  - name: "MonthlyTax"
    type: "periodic"
    period: "monthly"
    trigger: "Activity"
    output: "TaxLiability"
    calculation:
      type: "rate_table"
      reference: "TaxRates"
    execution_strategy: "backward_chained"

# Rate Tables
rate_tables:
  - name: "DayCallRates"
    input_unit: "minutes"
    output_unit: "USD"
    brackets:
      - up_to_minutes: 1
        rate_per_minute: 0.98
      - up_to_minutes: null
        rate_per_minute: 0.30

  - name: "EveningCallRates"
    input_unit: "minutes"
    output_unit: "USD"
    brackets:
      - up_to_minutes: 1
        rate_per_minute: 0.70
      - up_to_minutes: 21
        rate_per_minute: 0.20
      - up_to_minutes: null
        rate_per_minute: 0.12

  - name: "TaxRates"
    input_unit: "USD"
    output_unit: "USD"
    brackets:
      - up_to_amount: 50.00
        rate: 0.06
      - up_to_amount: null
        rate: 0.04

# Accounting Practices
accounting_practices:
  - name: "BasicResidential"
    description: "Standard residential billing plan"
    posting_rules:
      - "DayEveningSplit"
      - "DayCharging"
      - "EveningCharging"
      - "MonthlyTax"
    account_structure:
      - "Network"
      - "BasicTime"
      - "DayTime"
      - "EveningTime"
      - "Activity"
      - "TaxLiability"
```

### Customer Account Setup Configuration

```yaml
# customer-accounts.yaml
customer:
  id: "CUST-001"
  name: "Adams"
  accounting_practice: "BasicResidential"

service_accounts:
  - phone_line: "617-123-1234"
    accounts:
      - type: "Network"
        account_id: "CUST-001-NET-001"
      - type: "BasicTime"
        account_id: "CUST-001-BT-001"
      - type: "DayTime"
        account_id: "CUST-001-DT-001"
      - type: "EveningTime"
        account_id: "CUST-001-ET-001"
      - type: "Activity"
        account_id: "CUST-001-ACT-001"
      - type: "TaxLiability"
        account_id: "CUST-001-TAX-001"
```

### Transaction Example

```yaml
# sample-transaction.yaml
transaction:
  id: "TXN-20240101-001"
  type: "phone_call"
  when_charged: "2024-01-01T13:15:00"
  when_booked: "2024-01-01T14:00:00"
  entries:
    - account: "CUST-001-NET-001"
      amount: -10
      unit: "minutes"
    - account: "CUST-001-BT-001"
      amount: 10
      unit: "minutes"
  metadata:
    call_duration: "10 minutes"
    call_type: "local"
```

## Integration Points

### Connection to DDD Tactical Patterns

| Analysis Pattern | DDD Equivalent | Notes |
|-----------------|----------------|-------|
| Account | Aggregate Root | Encapsulates entries, enforces invariants |
| Entry | Domain Event | Immutable fact; can use Event Sourcing |
| Transaction | Domain Service / Saga | Coordinates multi-aggregate changes |
| Posting Rule | Domain Service / Policy | Encapsulates business rule |
| Account Type | Value Object / Type Object | Classification at knowledge level |
| Accounting Practice | Bounded Context Strategy | Groups related rules |

### Event-Driven Architecture Integration

```yaml
# Event definitions
domain_events:
  - name: "EntryPosted"
    properties:
      - account_id
      - entry_id
      - amount
      - when_charged
      - when_booked
    triggers:
      - posting_rule_evaluation

  - name: "TransactionCompleted"
    properties:
      - transaction_id
      - entries[]
      - creator_rule
    triggers:
      - audit_logging
      - notification_service

  - name: "AccountProcessed"
    properties:
      - account_id
      - last_processed_entry
      - rules_fired[]
    triggers:
      - downstream_account_processing
```

### API Design Considerations

```yaml
# REST API endpoints
api_endpoints:
  accounts:
    - GET /accounts/{id}
    - GET /accounts/{id}/balance
    - GET /accounts/{id}/balance?asOf={date}
    - GET /accounts/{id}/entries
    - GET /accounts/{id}/entries?from={date}&to={date}

  transactions:
    - POST /transactions
    - GET /transactions/{id}
    - POST /transactions/{id}/reverse

  processing:
    - POST /accounts/{id}/process
    - POST /practices/{id}/process-all
```

## Sources and References

### Primary Source
- Fowler, Martin. *Analysis Patterns: Reusable Object Models*. Addison-Wesley, 1997. Chapters 6 and 7.

### Online Resources
- [Martin Fowler - Analysis Patterns Book](https://martinfowler.com/books/ap.html)
- [Account Pattern](https://martinfowler.com/eaaDev/Account.html)
- [Accounting Transaction Pattern](https://martinfowler.com/eaaDev/AccountingTransaction.html)
- [Accounting Entry Pattern](https://martinfowler.com/eaaDev/AccountingEntry.html)
- [Patterns for Accounting Narrative](https://martinfowler.com/eaaDev/AccountingNarrative.html)
- [UML Diagrams for Chapter 6](https://martinfowler.com/apsupp/apchap6.pdf)

### Related Patterns
- Gamma et al. *Design Patterns: Elements of Reusable Object-Oriented Software* (Strategy, Composite, Observer)
- Hay, David. *Data Model Patterns: Conventions of Thought* (Alternative accounting perspective)

### Implementations
- [GitHub: accounting-pattern](https://github.com/grahambrooks/accounting-pattern) - Java implementation
- [GitHub: acc](https://github.com/knoguchi/acc) - Python implementation

## Open Questions

1. **Eventual Consistency**: How should posting rule execution handle failures in a distributed system? What consistency guarantees are required between trigger and output accounts?

2. **Performance at Scale**: For high-volume transaction systems, how should the balance calculation be optimized? Caching strategies? Materialized views?

3. **Temporal Queries**: How to efficiently support "balance as of date" queries when entries may be booked retroactively?

4. **Rule Versioning**: When a posting rule changes, how should historical entries be treated? Recalculated or preserved with the old rule?

5. **Multi-tenancy**: How to structure account types and posting rules in a multi-tenant system where each tenant may have different configurations?

6. **Audit and Compliance**: What additional metadata should entries and transactions carry for regulatory compliance?

7. **Integration with Event Sourcing**: Should entries be the primary events, or should domain events generate entries? What are the trade-offs?

8. **Testing Strategy**: How to effectively test complex posting rule networks? Property-based testing approaches?

9. **Real-time vs. Batch**: What criteria determine when to use eager vs. batch processing? How to handle hybrid scenarios?

10. **Error Correction**: Beyond reversal entries, what patterns support error correction while maintaining audit trails?
