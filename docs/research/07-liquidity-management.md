# Liquidity Management Domain

## Summary

This document provides comprehensive research on liquidity management in corporate treasury and banking systems. It covers sweep structures, cash pooling mechanisms (both physical and notional), virtual account management, and cross-border liquidity considerations. The domain model supports multi-currency operations, hierarchical sweep structures, and integration with modern payment systems including SWIFT gpi and ISO 20022 messaging.

Liquidity management is a centralized cash and treasury management strategy that optimizes cash flow, reduces borrowing costs, and improves financial efficiency across corporate entities. Modern implementations leverage virtual accounts, API-driven automation, and real-time visibility to provide treasurers with unprecedented control over global cash positions.

## Research Questions Addressed

### 1. How do sweep hierarchies and rules work?

Sweep hierarchies define parent-child relationships between accounts where cash is automatically transferred based on configurable rules. The hierarchy typically consists of:

- **Master/Header Account**: The top-level concentration account that receives swept funds
- **Sub-Accounts**: Operating accounts that participate in the sweep structure
- **Intermediate Nodes**: Optional mid-level accounts for regional or divisional concentration

Sweep rules define:
- **Target Balance**: The desired balance to maintain in sub-accounts
- **Trigger Threshold**: Balance level that initiates a sweep
- **Transfer Limits**: Minimum and maximum transfer amounts
- **Direction**: One-way (concentration only) or two-way (funding and concentration)
- **Timing**: End-of-day, intraday, or real-time execution
- **Priority**: Order of execution when multiple sweeps compete for funds

### 2. What is the relationship between physical and virtual accounts?

Physical accounts are actual demand deposit accounts (DDAs) held at banks with real balances and transaction capabilities. Virtual accounts are logical sub-divisions of a physical account that enable:

- **Segregation**: Separate tracking of funds within one physical account
- **Identification**: Unique account numbers for payment routing and reconciliation
- **Reporting**: Individual statements and balance visibility per virtual account
- **No Movement**: Funds remain in the underlying physical account

The relationship is hierarchical:
```
Physical Account (DDA)
  |-- Virtual Account 1 (Customer A receivables)
  |-- Virtual Account 2 (Customer B receivables)
  |-- Virtual Account 3 (Payroll)
  |-- Virtual Account 4 (Vendor payments)
```

### 3. How is notional pooling balance aggregation calculated?

Notional pooling aggregates balances across participating accounts without physical fund movement. The calculation process:

1. **Balance Collection**: Gather end-of-day balances from all pool participants
2. **Currency Conversion**: Convert foreign currency balances to pool base currency using applicable FX rates
3. **Net Position Calculation**: Sum all debit and credit balances to determine net pool position
4. **Interest Calculation**: Apply interest rates to the net position rather than individual accounts
5. **Advantage Interest Distribution**: Calculate the benefit (difference between pooled vs. individual interest) and allocate to participants

**Formula for Advantage Interest:**
```
Advantage Interest = Interest on Net Pool Balance - Sum of Individual Account Interest
```

### 4. What events trigger sweep and pooling operations?

Sweep and pooling operations are triggered by:

- **Time-Based Triggers**:
  - End-of-day cutoff times
  - Intraday scheduled intervals
  - Real-time (continuous monitoring)

- **Balance-Based Triggers**:
  - Balance exceeds upper threshold (sweep out)
  - Balance falls below lower threshold (sweep in/fund)
  - Target balance deviation beyond tolerance

- **Transaction-Based Triggers**:
  - High-value payment posted
  - Batch payment file processed
  - Specific transaction types received

- **Manual Triggers**:
  - Treasury user-initiated sweeps
  - Emergency liquidity requests
  - Ad-hoc concentration instructions

## Key Findings

### Liquidity Management Overview

Liquidity management encompasses the strategies, structures, and systems used to optimize cash positions across an organization. Key objectives include:

1. **Cash Visibility**: Real-time view of cash positions across all accounts and entities
2. **Working Capital Optimization**: Minimize idle cash and reduce external borrowing
3. **Interest Optimization**: Maximize returns on surplus cash, minimize borrowing costs
4. **Risk Management**: Reduce counterparty exposure and FX risk
5. **Operational Efficiency**: Automate manual processes and reduce banking costs

Modern liquidity management is evolving from periodic batch processing to real-time, API-driven automation with rules-based workflows integrated directly with ERP and payment systems.

### Sweep Structures

#### Zero-Balance Sweeps

Zero-balance accounts (ZBA) maintain a zero balance by automatically transferring all funds to/from a master account:

**Characteristics:**
- Sub-account balance is zero at end of day
- All surplus swept to master account (concentration)
- All deficits funded from master account
- Creates intercompany loan positions between entities

**Configuration:**
```yaml
sweep_structure:
  type: zero_balance
  master_account: "ACC-MASTER-001"
  sub_accounts:
    - account_id: "ACC-SUB-001"
      entity: "Subsidiary A"
      direction: bidirectional
      concentration_priority: 1
      funding_priority: 1
    - account_id: "ACC-SUB-002"
      entity: "Subsidiary B"
      direction: bidirectional
      concentration_priority: 2
      funding_priority: 2
  schedule:
    type: end_of_day
    cutoff_time: "17:00"
    timezone: "America/New_York"
```

**Intercompany Treatment:**
- Movements create intercompany loan receivables/payables
- Header entity acts as internal bank
- Interest charged/credited based on internal rates
- Transfer pricing compliance required

#### Target-Balance Sweeps

Target balance sweeps maintain a specified balance in sub-accounts:

**Characteristics:**
- Configurable target balance per account
- Sweep only excess above target (concentration)
- Fund only deficit below target
- Allows operational float for payment needs

**Configuration:**
```yaml
sweep_structure:
  type: target_balance
  master_account: "ACC-MASTER-001"
  sub_accounts:
    - account_id: "ACC-SUB-001"
      target_balance:
        amount: 50000.00
        currency: "USD"
      tolerance:
        upper: 5000.00  # Sweep when above 55,000
        lower: 5000.00  # Fund when below 45,000
      direction: bidirectional
    - account_id: "ACC-SUB-002"
      target_balance:
        amount: 25000.00
        currency: "USD"
      tolerance:
        upper: 2500.00
        lower: 2500.00
      direction: concentration_only
```

#### Threshold Sweeps

Threshold sweeps trigger when balances cross defined thresholds:

**Types:**
- **Upper Threshold**: Sweep when balance exceeds maximum
- **Lower Threshold**: Fund when balance falls below minimum
- **Band Threshold**: Maintain balance within a range

**Configuration:**
```yaml
sweep_structure:
  type: threshold
  master_account: "ACC-MASTER-001"
  sub_accounts:
    - account_id: "ACC-SUB-001"
      thresholds:
        upper:
          amount: 100000.00
          action: sweep_excess
          destination: master
        lower:
          amount: 10000.00
          action: fund_deficit
          source: master
          fund_to: target  # Fund to target, not just minimum
          target_amount: 50000.00
```

#### Sweep Hierarchies

Multi-level sweep hierarchies enable regional concentration before global pooling:

**Structure Example:**
```
Global Master (Corporate Treasury)
  |
  |-- Regional Master (EMEA)
  |     |-- Country Pool (Germany)
  |     |     |-- Operating Account (Munich)
  |     |     |-- Operating Account (Berlin)
  |     |-- Country Pool (UK)
  |           |-- Operating Account (London)
  |
  |-- Regional Master (APAC)
        |-- Country Pool (Singapore)
        |-- Country Pool (Japan)
```

**Configuration:**
```yaml
sweep_hierarchy:
  name: "Global Cash Concentration"
  root:
    account_id: "GLOBAL-MASTER"
    entity: "Corporate Treasury"
    children:
      - account_id: "EMEA-MASTER"
        entity: "EMEA Regional Treasury"
        sweep_type: target_balance
        target_balance: 1000000.00
        children:
          - account_id: "DE-POOL"
            entity: "Germany Pool"
            sweep_type: zero_balance
            children:
              - account_id: "DE-MUNICH-OPS"
                sweep_type: zero_balance
              - account_id: "DE-BERLIN-OPS"
                sweep_type: zero_balance
          - account_id: "UK-POOL"
            entity: "UK Pool"
            sweep_type: zero_balance
      - account_id: "APAC-MASTER"
        entity: "APAC Regional Treasury"
        sweep_type: target_balance
        target_balance: 500000.00
```

#### Sweep Scheduling

**Timing Options:**

| Schedule Type | Description | Use Case |
|---------------|-------------|----------|
| End-of-Day | Single sweep at day-end cutoff | Standard concentration |
| Intraday | Multiple sweeps at fixed intervals | Active liquidity management |
| Real-Time | Continuous balance monitoring | High-volume operations |
| On-Demand | Manual trigger by treasury | Ad-hoc requirements |

**Schedule Configuration:**
```yaml
sweep_schedule:
  primary:
    type: end_of_day
    cutoff_time: "16:30"
    timezone: "America/New_York"
    business_days_only: true
    holiday_calendar: "US_FEDERAL"

  intraday:
    enabled: true
    frequency: "2H"  # Every 2 hours
    start_time: "09:00"
    end_time: "15:00"
    trigger_threshold: 100000.00  # Only if balance exceeds

  real_time:
    enabled: false
    balance_threshold: 500000.00
    cooldown_period: "30M"  # Minimum time between sweeps
```

### Cash Pooling

#### Physical Pooling (Cash Concentration)

Physical pooling involves actual movement of funds between accounts:

**Characteristics:**
- Funds physically transferred to concentration account
- Sub-accounts show actual balance changes
- Creates intercompany loan positions
- Subject to transfer pricing rules

**Structure:**
```yaml
physical_pool:
  pool_id: "POOL-PHYS-001"
  name: "Global Physical Pool"
  pool_type: physical
  header_account:
    account_id: "HEADER-001"
    entity: "Treasury Center SA"
    bank: "Deutsche Bank"
    currency: "EUR"

  participants:
    - participant_id: "PART-001"
      account_id: "SUB-DE-001"
      entity: "German Subsidiary GmbH"
      currency: "EUR"
      sweep_type: zero_balance
      intercompany_treatment:
        loan_type: demand_loan
        interest_rate_type: variable
        base_rate: "EURIBOR_1M"
        spread_bps: 50

    - participant_id: "PART-002"
      account_id: "SUB-FR-001"
      entity: "French Subsidiary SAS"
      currency: "EUR"
      sweep_type: target_balance
      target_balance: 100000.00
```

#### Notional Pooling

Notional pooling calculates interest on aggregated balances without fund movement:

**Characteristics:**
- No physical transfer of funds
- Each account maintains its own balance
- Bank calculates interest on net position
- Simpler operational model
- Not available in all jurisdictions (prohibited in US, restricted in many countries)

**Interest Calculation:**
```yaml
notional_pool:
  pool_id: "POOL-NOT-001"
  name: "European Notional Pool"
  pool_type: notional
  pool_currency: "EUR"

  interest_calculation:
    method: net_balance
    frequency: daily
    compounding: monthly

    credit_tiers:
      - from_amount: 0
        to_amount: 1000000
        rate_type: variable
        base_rate: "EURIBOR_1M"
        spread_bps: -25
      - from_amount: 1000000
        to_amount: null  # No upper limit
        rate_type: variable
        base_rate: "EURIBOR_1M"
        spread_bps: -15

    debit_tiers:
      - from_amount: 0
        to_amount: 500000
        rate_type: variable
        base_rate: "EURIBOR_1M"
        spread_bps: 100
      - from_amount: 500000
        to_amount: null
        rate_type: variable
        base_rate: "EURIBOR_1M"
        spread_bps: 75

  advantage_distribution:
    method: balance_weighted
    allocation_frequency: monthly
```

**Balance Aggregation Example:**
```yaml
notional_pool_positions:
  pool_id: "POOL-NOT-001"
  calculation_date: "2024-01-15"

  participant_balances:
    - participant_id: "PART-001"
      account_balance: 500000.00
      currency: "EUR"
      balance_type: credit

    - participant_id: "PART-002"
      account_balance: -200000.00
      currency: "EUR"
      balance_type: debit

    - participant_id: "PART-003"
      account_balance: 150000.00
      currency: "EUR"
      balance_type: credit

  aggregation:
    gross_credit: 650000.00
    gross_debit: 200000.00
    net_balance: 450000.00

  interest_calculation:
    individual_interest:
      - participant_id: "PART-001"
        interest: 208.33  # Credit interest
      - participant_id: "PART-002"
        interest: -333.33  # Debit interest
      - participant_id: "PART-003"
        interest: 62.50
      total_individual: -62.50

    pooled_interest:
      net_balance: 450000.00
      rate_applied: 0.0325  # 3.25%
      interest_amount: 406.25

    advantage_interest: 468.75  # Pooled - Individual
```

#### Interest Optimization

Interest optimization is achieved through:

1. **Netting Benefit**: Offsetting debit and credit balances reduces net borrowing
2. **Rate Benefit**: Better rates on larger pooled balances
3. **Internal Funding**: Surplus entities fund deficit entities at internal rates

**Interest Rate Structure:**
```yaml
pool_interest_rates:
  pool_id: "POOL-001"
  effective_date: "2024-01-01"

  external_rates:
    credit:
      base_rate: "SOFR"
      spread_bps: -50  # Below market
    debit:
      base_rate: "SOFR"
      spread_bps: 150  # Above market

  internal_rates:
    # Rates between pool header and participants
    intercompany_credit:
      base_rate: "SOFR"
      spread_bps: -25  # Better than external credit
    intercompany_debit:
      base_rate: "SOFR"
      spread_bps: 75   # Better than external debit

  advantage_allocation:
    # How to distribute benefit between header and participants
    header_share: 0.20   # 20% to header for administration
    participant_share: 0.80  # 80% to participants by balance
```

#### Cross-Currency Pooling

Multi-currency pools handle balances in different currencies:

**Approaches:**

1. **Multi-Currency Notional Pool (MCNP)**: Notional offset across currencies
2. **Physical Cross-Currency Concentration**: FX conversion and physical movement
3. **Overlay Structure**: Mirror accounts in single currency for pooling

**Configuration:**
```yaml
multi_currency_pool:
  pool_id: "POOL-MC-001"
  name: "Global Multi-Currency Pool"
  base_currency: "USD"

  currency_accounts:
    - currency: "EUR"
      account_id: "MC-EUR-001"
      notional_offset: true
      fx_conversion:
        enabled: true
        timing: end_of_day
        rate_source: "ECB"

    - currency: "GBP"
      account_id: "MC-GBP-001"
      notional_offset: true
      fx_conversion:
        enabled: false  # Notional only

    - currency: "JPY"
      account_id: "MC-JPY-001"
      notional_offset: false  # Separate pool
      fx_conversion:
        enabled: true
        timing: on_demand

  fx_management:
    hedging_strategy: natural_offset
    threshold_for_conversion: 100000.00
    approved_conversion_pairs:
      - from: "EUR"
        to: "USD"
      - from: "GBP"
        to: "USD"
```

### Virtual Account Management

#### Virtual Account Structure

Virtual accounts create logical sub-divisions within a physical account:

**Hierarchy:**
```
Bank
  |-- Physical Account (DDA)
        |-- Virtual Account Structure
              |-- Virtual Account 1 (with unique identifier)
              |-- Virtual Account 2 (with unique identifier)
              |-- Virtual Account 3 (nested under VA1)
```

**Configuration:**
```yaml
virtual_account_structure:
  structure_id: "VAS-001"
  name: "Corporate Receivables Structure"

  physical_account:
    account_id: "DDA-001"
    bank: "JP Morgan"
    account_number: "123456789"
    routing_number: "021000021"
    currency: "USD"
    entity: "Corporate Treasury"

  virtual_accounts:
    - virtual_account_id: "VA-CUST-001"
      name: "Customer A Receivables"
      virtual_account_number: "123456789001"
      purpose: receivables
      customer_reference: "CUST-A"
      auto_reconciliation: true

    - virtual_account_id: "VA-CUST-002"
      name: "Customer B Receivables"
      virtual_account_number: "123456789002"
      purpose: receivables
      customer_reference: "CUST-B"
      auto_reconciliation: true

    - virtual_account_id: "VA-PAYROLL"
      name: "Payroll Operations"
      virtual_account_number: "123456789100"
      purpose: disbursements
      funding_source: "VA-TREASURY"

    - virtual_account_id: "VA-TREASURY"
      name: "Treasury Operations"
      virtual_account_number: "123456789999"
      purpose: treasury
      is_header: true
```

#### Payment Routing

Virtual accounts enable automatic payment identification and routing:

**Inbound Payment Routing:**
```yaml
payment_routing:
  structure_id: "VAS-001"

  inbound_rules:
    - rule_id: "ROUTE-001"
      description: "Route by virtual account number"
      match_criteria:
        field: beneficiary_account
        pattern: "123456789\\d{3}"
      action:
        route_to: matched_virtual_account
        create_incoming_payment_detail: true

    - rule_id: "ROUTE-002"
      description: "Route by reference"
      match_criteria:
        field: payment_reference
        pattern: "INV-\\d{6}"
      action:
        lookup: customer_invoice_mapping
        route_to: customer_virtual_account

    - rule_id: "ROUTE-DEFAULT"
      description: "Unmatched payments"
      match_criteria:
        default: true
      action:
        route_to: "VA-UNALLOCATED"
        flag_for_review: true
```

**Outbound Payment Routing:**
```yaml
outbound_routing:
  structure_id: "VAS-001"

  disbursement_rules:
    - rule_id: "DISB-001"
      source_virtual_account: "VA-PAYROLL"
      payment_types: ["salary", "bonus"]
      debit_from: physical_account
      reference_prefix: "PAY"

    - rule_id: "DISB-002"
      source_virtual_account: "VA-AP"
      payment_types: ["vendor_payment"]
      debit_from: physical_account
      approval_required: true
      limit: 100000.00
```

#### Reconciliation

Virtual accounts automate reconciliation through unique identifiers:

**Reconciliation Process:**
```yaml
reconciliation_config:
  structure_id: "VAS-001"

  auto_reconciliation:
    enabled: true
    matching_rules:
      - rule_id: "MATCH-001"
        description: "Exact amount and reference match"
        criteria:
          - field: amount
            match: exact
          - field: reference
            match: exact
        confidence: high
        auto_apply: true

      - rule_id: "MATCH-002"
        description: "Amount match with fuzzy reference"
        criteria:
          - field: amount
            match: exact
          - field: reference
            match: fuzzy
            threshold: 0.8
        confidence: medium
        auto_apply: false
        flag_for_review: true

  unmatched_handling:
    aging_threshold_days: 3
    escalation_email: "treasury@company.com"
    auto_return_after_days: 30
```

**Reconciliation Status Tracking:**
```yaml
reconciliation_status:
  virtual_account_id: "VA-CUST-001"
  period: "2024-01"

  summary:
    total_transactions: 1250
    auto_reconciled: 1180
    manually_reconciled: 45
    pending_review: 20
    unmatched: 5

  metrics:
    straight_through_rate: 0.944  # 94.4%
    average_reconciliation_time: "2.5 hours"

  exceptions:
    - transaction_id: "TXN-001"
      amount: 5000.00
      received_date: "2024-01-15"
      status: pending_review
      reason: "Reference mismatch"
```

#### Reporting

Virtual account reporting provides granular visibility:

**Report Types:**
```yaml
virtual_account_reports:
  structure_id: "VAS-001"

  balance_report:
    frequency: daily
    format: camt.053
    include_virtual_accounts: true
    consolidation_level: structure

  transaction_report:
    frequency: real_time
    format: camt.054
    filter_by_virtual_account: true

  reconciliation_report:
    frequency: daily
    include_metrics: true
    exception_details: true

  position_report:
    frequency: hourly
    include_intraday_balances: true
    fx_conversion: true
    base_currency: "USD"
```

### Cross-Border Considerations

**Regulatory Constraints:**

| Region | Physical Pooling | Notional Pooling | Cross-Border |
|--------|------------------|------------------|--------------|
| US | Allowed | Not Allowed | Restricted |
| EU | Allowed | Allowed | Allowed (within EU) |
| UK | Allowed | Allowed | Allowed |
| China | Restricted | Not Allowed | Highly Restricted |
| India | Restricted | Not Allowed | Restricted |
| Singapore | Allowed | Allowed | Allowed |
| Brazil | Restricted | Not Allowed | Restricted |

**Cross-Border Pool Configuration:**
```yaml
cross_border_pool:
  pool_id: "POOL-XB-001"
  name: "EMEA Cross-Border Pool"

  jurisdictional_rules:
    - country: "DE"
      pooling_type: [physical, notional]
      cross_border: true
      withholding_tax: false
      documentation_required:
        - intercompany_loan_agreement
        - transfer_pricing_documentation

    - country: "FR"
      pooling_type: [physical, notional]
      cross_border: true
      withholding_tax: true
      withholding_rate: 0.0
      documentation_required:
        - intercompany_loan_agreement

    - country: "CH"
      pooling_type: [physical]
      cross_border: true
      withholding_tax: true
      withholding_rate: 0.35
      treaty_relief_available: true

  transfer_pricing:
    policy: arms_length
    benchmark_rate: "EURIBOR_3M"
    credit_spread_range:
      min_bps: 25
      max_bps: 100
    debit_spread_range:
      min_bps: 50
      max_bps: 150
    documentation_frequency: annual
```

**SWIFT gpi Integration:**
```yaml
swift_gpi_config:
  enabled: true

  tracking:
    uetr_generation: automatic
    status_updates: real_time

  features:
    - gCCT  # Cross-border payments
    - gCOV  # Cover payments
    - gSRP  # Stop and recall
    - gFIT  # Financial institution transfer

  liquidity_benefits:
    - real_time_tracking
    - predictable_settlement
    - fee_transparency
    - faster_reconciliation
```

## Domain Model Elements

### Core Entities

```yaml
domain_model:
  entities:

    # Account Entities
    PhysicalAccount:
      description: "Actual bank account (DDA)"
      attributes:
        - account_id: string
        - account_number: string
        - routing_number: string
        - bank_id: reference(Bank)
        - entity_id: reference(LegalEntity)
        - currency: string
        - account_type: enum[operating, concentration, investment]
        - status: enum[active, dormant, closed]

    VirtualAccount:
      description: "Logical sub-account within physical account"
      attributes:
        - virtual_account_id: string
        - virtual_account_number: string
        - physical_account_id: reference(PhysicalAccount)
        - name: string
        - purpose: enum[receivables, disbursements, treasury, reconciliation]
        - status: enum[active, suspended, closed]
        - metadata: map

    # Pool Entities
    LiquidityPool:
      description: "Cash pool structure"
      attributes:
        - pool_id: string
        - name: string
        - pool_type: enum[physical, notional, hybrid]
        - base_currency: string
        - header_account_id: reference(PhysicalAccount)
        - status: enum[active, suspended]

    PoolParticipant:
      description: "Account participating in pool"
      attributes:
        - participant_id: string
        - pool_id: reference(LiquidityPool)
        - account_id: reference(PhysicalAccount)
        - participation_type: enum[header, participant]
        - sweep_type: enum[zero_balance, target_balance, threshold]
        - target_balance: money
        - effective_date: date
        - termination_date: date

    # Sweep Entities
    SweepStructure:
      description: "Sweep configuration"
      attributes:
        - sweep_id: string
        - name: string
        - master_account_id: reference(PhysicalAccount)
        - sweep_type: enum[zero_balance, target_balance, threshold]
        - direction: enum[concentration, funding, bidirectional]
        - status: enum[active, suspended]

    SweepRule:
      description: "Rules governing sweep behavior"
      attributes:
        - rule_id: string
        - sweep_id: reference(SweepStructure)
        - sub_account_id: reference(PhysicalAccount)
        - target_balance: money
        - threshold_upper: money
        - threshold_lower: money
        - min_transfer: money
        - max_transfer: money
        - priority: integer

    SweepSchedule:
      description: "Timing configuration for sweeps"
      attributes:
        - schedule_id: string
        - sweep_id: reference(SweepStructure)
        - schedule_type: enum[end_of_day, intraday, real_time]
        - execution_time: time
        - frequency: string
        - timezone: string
        - holiday_calendar: string

    # Transaction Entities
    SweepTransaction:
      description: "Executed sweep movement"
      attributes:
        - transaction_id: string
        - sweep_id: reference(SweepStructure)
        - source_account_id: reference(PhysicalAccount)
        - destination_account_id: reference(PhysicalAccount)
        - amount: money
        - execution_timestamp: datetime
        - value_date: date
        - status: enum[pending, executed, failed, reversed]
        - intercompany_loan_id: reference(IntercompanyLoan)

    IntercompanyLoan:
      description: "Loan position from sweep"
      attributes:
        - loan_id: string
        - lender_entity_id: reference(LegalEntity)
        - borrower_entity_id: reference(LegalEntity)
        - principal_amount: money
        - currency: string
        - interest_rate: decimal
        - rate_type: enum[fixed, variable]
        - base_rate: string
        - spread_bps: integer
        - start_date: date
        - maturity_date: date

    # Interest Entities
    PoolInterestCalculation:
      description: "Interest calculation for pool"
      attributes:
        - calculation_id: string
        - pool_id: reference(LiquidityPool)
        - calculation_date: date
        - net_pool_balance: money
        - gross_credit_balance: money
        - gross_debit_balance: money
        - pooled_interest: money
        - individual_interest_total: money
        - advantage_interest: money

    ParticipantInterestAllocation:
      description: "Interest allocated to participant"
      attributes:
        - allocation_id: string
        - calculation_id: reference(PoolInterestCalculation)
        - participant_id: reference(PoolParticipant)
        - participant_balance: money
        - individual_interest: money
        - allocated_advantage: money
        - total_interest: money
```

### Enumerations

```yaml
enumerations:

  PoolType:
    values:
      - physical
      - notional
      - hybrid
    description: "Type of cash pooling arrangement"

  SweepType:
    values:
      - zero_balance
      - target_balance
      - threshold
      - percentage
    description: "Method of sweep calculation"

  SweepDirection:
    values:
      - concentration  # Sub to master only
      - funding        # Master to sub only
      - bidirectional  # Both directions
    description: "Direction of fund movement"

  ScheduleType:
    values:
      - end_of_day
      - intraday
      - real_time
      - on_demand
    description: "Timing of sweep execution"

  VirtualAccountPurpose:
    values:
      - receivables
      - disbursements
      - treasury
      - reconciliation
      - escrow
      - client_money
    description: "Intended use of virtual account"

  InterestRateType:
    values:
      - fixed
      - variable
    description: "Type of interest rate"

  BalanceType:
    values:
      - credit
      - debit
    description: "Nature of account balance"
```

## Patterns Identified

### 1. Hierarchical Concentration Pattern

Multi-level sweep hierarchy for global cash concentration:

```
Pattern: Hierarchical Concentration
Context: Multinational with regional treasury centers
Problem: Need to concentrate cash from local accounts to regional then global level
Solution:
  - Local accounts sweep to country pool
  - Country pools sweep to regional master
  - Regional masters sweep to global master
  - Each level can have different sweep rules and timing
```

### 2. Virtual Account Receivables Pattern

Using virtual accounts for automated receivables reconciliation:

```
Pattern: Virtual Account Receivables
Context: High volume of incoming payments from multiple customers
Problem: Manual reconciliation is time-consuming and error-prone
Solution:
  - Assign unique virtual account to each customer
  - Payment automatically identified by virtual account number
  - Auto-match to open invoices
  - Flag exceptions for manual review
```

### 3. In-House Bank Pattern

Centralized treasury acting as internal bank:

```
Pattern: In-House Bank
Context: Large corporate group with multiple subsidiaries
Problem: Multiple external banking relationships, fragmented liquidity
Solution:
  - Treasury center acts as internal bank (IHB)
  - Subsidiaries maintain internal accounts with IHB
  - IHB manages single external bank relationship
  - Internal funding at arm's length rates
  - POBO/COBO for payment/collection efficiency
```

### 4. Multi-Currency Notional Offset Pattern

Cross-currency interest optimization without FX conversion:

```
Pattern: Multi-Currency Notional Offset
Context: Multinational with balances in multiple currencies
Problem: FX conversion costs, timing mismatches
Solution:
  - Notional pool across currencies
  - Convert balances to base currency for interest calculation
  - No physical FX conversion required
  - Interest advantage shared across participants
```

### 5. Threshold-Triggered Investment Pattern

Automatic investment of excess liquidity:

```
Pattern: Threshold Investment
Context: Operating accounts with variable balances
Problem: Idle cash earns minimal interest
Solution:
  - Set upper threshold on operating account
  - Sweep excess to money market fund
  - Set lower threshold for automatic redemption
  - Maintain liquidity while optimizing returns
```

## Sample YAML Configurations

### Complete Physical Pool Configuration

```yaml
liquidity_pool:
  pool_id: "POOL-PHYS-GLOBAL"
  name: "Global Physical Cash Pool"
  description: "Zero-balance physical pool for global cash concentration"
  pool_type: physical
  base_currency: "USD"
  status: active
  effective_date: "2024-01-01"

  header_account:
    account_id: "ACC-HDR-001"
    account_number: "9876543210"
    bank:
      bank_id: "BANK-JPM"
      name: "JP Morgan"
      bic: "CHASUS33"
    entity:
      entity_id: "ENT-TREASURY"
      name: "Corporate Treasury Inc"
      country: "US"
    currency: "USD"

  participants:
    - participant_id: "PART-US-001"
      account:
        account_id: "ACC-US-OPS"
        account_number: "1111111111"
        bank_id: "BANK-JPM"
        currency: "USD"
      entity:
        entity_id: "ENT-US-SUB"
        name: "US Operating Subsidiary"
      sweep_config:
        sweep_type: zero_balance
        direction: bidirectional
        priority: 1
      intercompany:
        loan_agreement_id: "ICA-US-001"
        interest_rate:
          type: variable
          base_rate: "SOFR"
          credit_spread_bps: -25
          debit_spread_bps: 75

    - participant_id: "PART-UK-001"
      account:
        account_id: "ACC-UK-OPS"
        account_number: "2222222222"
        bank_id: "BANK-JPM-UK"
        currency: "GBP"
      entity:
        entity_id: "ENT-UK-SUB"
        name: "UK Operating Subsidiary Ltd"
      sweep_config:
        sweep_type: target_balance
        target_balance:
          amount: 100000.00
          currency: "GBP"
        direction: bidirectional
        priority: 2
      cross_currency:
        fx_conversion: end_of_day
        rate_source: "REUTERS"

  schedule:
    primary:
      type: end_of_day
      cutoff_time: "17:00"
      timezone: "America/New_York"
      business_days_only: true
      holiday_calendar: "US_TARGET"

    intraday:
      enabled: true
      times: ["11:00", "14:00"]
      timezone: "America/New_York"
      threshold_trigger: 500000.00

  rules:
    min_transfer_amount: 1000.00
    max_transfer_amount: 50000000.00
    rounding: nearest_cent

  notifications:
    sweep_execution:
      enabled: true
      recipients: ["treasury@company.com"]
    threshold_breach:
      enabled: true
      threshold: 10000000.00
      recipients: ["treasury-alerts@company.com"]
```

### Complete Notional Pool Configuration

```yaml
notional_pool:
  pool_id: "POOL-NOT-EMEA"
  name: "EMEA Notional Cash Pool"
  description: "Multi-currency notional pool for European subsidiaries"
  pool_type: notional
  base_currency: "EUR"
  status: active

  header_account:
    account_id: "ACC-NOT-HDR"
    bank:
      bank_id: "BANK-DB"
      name: "Deutsche Bank"
      bic: "DEUTDEFF"
    entity:
      entity_id: "ENT-EMEA-TREAS"
      name: "EMEA Treasury Center GmbH"
      country: "DE"

  participants:
    - participant_id: "NOT-DE-001"
      account_id: "ACC-DE-001"
      entity_id: "ENT-DE-SUB"
      currency: "EUR"
      include_in_offset: true

    - participant_id: "NOT-FR-001"
      account_id: "ACC-FR-001"
      entity_id: "ENT-FR-SUB"
      currency: "EUR"
      include_in_offset: true

    - participant_id: "NOT-UK-001"
      account_id: "ACC-UK-001"
      entity_id: "ENT-UK-SUB"
      currency: "GBP"
      include_in_offset: true
      fx_conversion:
        rate_source: "ECB"
        rate_type: closing

  interest_calculation:
    calculation_frequency: daily
    posting_frequency: monthly
    day_count_convention: "ACT/360"

    credit_rates:
      - tier_id: "CR-T1"
        from_balance: 0
        to_balance: 5000000
        rate:
          type: variable
          base_rate: "EURIBOR_1M"
          spread_bps: -30
      - tier_id: "CR-T2"
        from_balance: 5000000
        to_balance: null
        rate:
          type: variable
          base_rate: "EURIBOR_1M"
          spread_bps: -20

    debit_rates:
      - tier_id: "DR-T1"
        from_balance: 0
        to_balance: 2000000
        rate:
          type: variable
          base_rate: "EURIBOR_1M"
          spread_bps: 100
      - tier_id: "DR-T2"
        from_balance: 2000000
        to_balance: null
        rate:
          type: variable
          base_rate: "EURIBOR_1M"
          spread_bps: 75

    advantage_distribution:
      method: balance_weighted
      header_share: 0.15
      participant_share: 0.85
      minimum_distribution: 100.00

  reporting:
    daily_position:
      enabled: true
      format: "camt.053"
      delivery: "SWIFT"
    monthly_statement:
      enabled: true
      include_interest_detail: true
      delivery: "email"
```

### Virtual Account Structure Configuration

```yaml
virtual_account_structure:
  structure_id: "VAS-RECV-001"
  name: "Customer Receivables Virtual Structure"
  description: "Virtual accounts for automated receivables reconciliation"
  status: active

  physical_account:
    account_id: "DDA-MAIN-001"
    account_number: "9999888877"
    routing_number: "021000021"
    bank:
      bank_id: "BANK-JPM"
      name: "JP Morgan"
    entity:
      entity_id: "ENT-CORP"
      name: "Corporate Inc"
    currency: "USD"

  virtual_account_numbering:
    scheme: sequential
    prefix: "99998888"
    suffix_length: 4
    check_digit: true

  virtual_accounts:
    - virtual_account_id: "VA-TREAS"
      virtual_account_number: "999988889999"
      name: "Treasury Header"
      purpose: treasury
      is_header: true

    - virtual_account_id: "VA-CUST-ACME"
      virtual_account_number: "999988880001"
      name: "ACME Corp Receivables"
      purpose: receivables
      customer:
        customer_id: "CUST-ACME"
        name: "ACME Corporation"
      reconciliation:
        auto_match: true
        match_rules: ["exact_amount_reference", "amount_within_tolerance"]
        tolerance_percent: 0.01

    - virtual_account_id: "VA-CUST-GLOBEX"
      virtual_account_number: "999988880002"
      name: "Globex Inc Receivables"
      purpose: receivables
      customer:
        customer_id: "CUST-GLOBEX"
        name: "Globex Inc"
      reconciliation:
        auto_match: true
        match_rules: ["exact_amount_reference"]

  routing_rules:
    inbound:
      - rule_id: "INBOUND-VA-MATCH"
        priority: 1
        condition:
          field: "beneficiary_account"
          operator: "matches"
          value: "99998888\\d{4}"
        action:
          type: "route_to_virtual_account"
          extract_va_from: "beneficiary_account"

      - rule_id: "INBOUND-REF-MATCH"
        priority: 2
        condition:
          field: "payment_reference"
          operator: "matches"
          value: "INV-\\d{8}"
        action:
          type: "lookup_and_route"
          lookup_table: "invoice_customer_mapping"

      - rule_id: "INBOUND-DEFAULT"
        priority: 999
        condition:
          default: true
        action:
          type: "route_to_virtual_account"
          virtual_account_id: "VA-UNALLOCATED"
          flag_for_review: true

  reporting:
    balance_reporting:
      enabled: true
      frequency: "daily"
      format: "camt.053"
      include_virtual_balances: true

    transaction_notification:
      enabled: true
      format: "camt.054"
      real_time: true

    reconciliation_report:
      enabled: true
      frequency: "daily"
      include_exceptions: true
```

### Sweep Hierarchy Configuration

```yaml
sweep_hierarchy:
  hierarchy_id: "SWEEP-GLOBAL-001"
  name: "Global Cash Concentration Hierarchy"
  description: "Three-tier sweep hierarchy: Local -> Regional -> Global"
  status: active

  global_master:
    account_id: "ACC-GLOBAL-MASTER"
    entity_id: "ENT-GLOBAL-TREASURY"
    currency: "USD"

  regions:
    - region_id: "REGION-AMERICAS"
      name: "Americas Region"
      regional_master:
        account_id: "ACC-AMERICAS-MASTER"
        entity_id: "ENT-AMERICAS-TREASURY"
        currency: "USD"
      sweep_to_global:
        sweep_type: target_balance
        target_balance: 5000000.00
        schedule:
          type: end_of_day
          cutoff_time: "18:00"
          timezone: "America/New_York"

      countries:
        - country_id: "COUNTRY-US"
          name: "United States"
          country_pool:
            account_id: "ACC-US-POOL"
            entity_id: "ENT-US-HOLDING"
            currency: "USD"
          sweep_to_regional:
            sweep_type: zero_balance
            schedule:
              type: end_of_day
              cutoff_time: "17:00"
              timezone: "America/New_York"

          operating_accounts:
            - account_id: "ACC-US-NYC"
              entity_id: "ENT-US-NYC"
              name: "New York Operations"
              sweep_type: zero_balance

            - account_id: "ACC-US-CHI"
              entity_id: "ENT-US-CHI"
              name: "Chicago Operations"
              sweep_type: zero_balance

        - country_id: "COUNTRY-CA"
          name: "Canada"
          country_pool:
            account_id: "ACC-CA-POOL"
            entity_id: "ENT-CA-HOLDING"
            currency: "CAD"
          sweep_to_regional:
            sweep_type: target_balance
            target_balance: 500000.00
            cross_currency:
              enabled: true
              conversion_timing: with_sweep

          operating_accounts:
            - account_id: "ACC-CA-TOR"
              entity_id: "ENT-CA-TOR"
              sweep_type: zero_balance

    - region_id: "REGION-EMEA"
      name: "EMEA Region"
      regional_master:
        account_id: "ACC-EMEA-MASTER"
        entity_id: "ENT-EMEA-TREASURY"
        currency: "EUR"
      sweep_to_global:
        sweep_type: target_balance
        target_balance: 3000000.00
        cross_currency:
          enabled: true
          conversion_timing: end_of_day
        schedule:
          type: end_of_day
          cutoff_time: "23:00"
          timezone: "Europe/London"

      countries:
        - country_id: "COUNTRY-DE"
          name: "Germany"
          country_pool:
            account_id: "ACC-DE-POOL"
            entity_id: "ENT-DE-HOLDING"
            currency: "EUR"
          sweep_to_regional:
            sweep_type: zero_balance

          operating_accounts:
            - account_id: "ACC-DE-FRA"
              sweep_type: zero_balance
            - account_id: "ACC-DE-MUC"
              sweep_type: zero_balance

  execution_order:
    - level: 1
      description: "Operating accounts to country pools"
      timing: "T+0 17:00 local"
    - level: 2
      description: "Country pools to regional masters"
      timing: "T+0 18:00 local"
    - level: 3
      description: "Regional masters to global master"
      timing: "T+0 23:00 UTC"
```

## Integration Points

### Banking System Integration

```yaml
integration:
  banking_channels:
    - channel_id: "SWIFT"
      description: "SWIFT messaging for payments and reporting"
      message_types:
        - MT940  # Account statement (legacy)
        - MT942  # Interim statement (legacy)
        - camt.053  # ISO 20022 account statement
        - camt.054  # ISO 20022 credit/debit notification
        - pain.001  # Payment initiation

    - channel_id: "HOST_TO_HOST"
      description: "Direct bank connectivity"
      banks:
        - bank_id: "BANK-JPM"
          protocol: "SFTP"
          formats: ["BAI2", "ISO20022"]
        - bank_id: "BANK-CITI"
          protocol: "SWIFT_FILEACT"
          formats: ["ISO20022"]

    - channel_id: "API"
      description: "Real-time API connectivity"
      providers:
        - provider: "JP Morgan ACCESS"
          capabilities: ["balance_inquiry", "payment_initiation", "sweep_trigger"]
        - provider: "Citi TTS"
          capabilities: ["virtual_account_management", "liquidity_reporting"]

  treasury_management_system:
    - system_id: "TMS"
      integration_type: "API"
      data_flows:
        - direction: inbound
          data: ["bank_statements", "balance_positions"]
          frequency: "real_time"
        - direction: outbound
          data: ["payment_files", "sweep_instructions"]
          frequency: "on_demand"

  erp_integration:
    - system_id: "ERP"
      integration_type: "file_based"
      data_flows:
        - direction: inbound
          data: ["payment_requests", "cash_forecasts"]
        - direction: outbound
          data: ["bank_statements", "reconciliation_data"]
```

### Event-Driven Architecture

```yaml
events:
  sweep_events:
    - event_type: "SWEEP_TRIGGERED"
      description: "Sweep execution initiated"
      payload:
        sweep_id: string
        trigger_type: enum[scheduled, threshold, manual]
        trigger_timestamp: datetime

    - event_type: "SWEEP_EXECUTED"
      description: "Sweep successfully completed"
      payload:
        sweep_id: string
        transaction_id: string
        source_account: string
        destination_account: string
        amount: money
        value_date: date

    - event_type: "SWEEP_FAILED"
      description: "Sweep execution failed"
      payload:
        sweep_id: string
        error_code: string
        error_message: string
        retry_scheduled: boolean

  pool_events:
    - event_type: "POOL_BALANCE_CALCULATED"
      description: "Daily pool balance aggregation completed"
      payload:
        pool_id: string
        calculation_date: date
        net_balance: money
        participant_count: integer

    - event_type: "INTEREST_CALCULATED"
      description: "Pool interest calculation completed"
      payload:
        pool_id: string
        period_start: date
        period_end: date
        total_interest: money
        advantage_interest: money

  virtual_account_events:
    - event_type: "PAYMENT_RECEIVED"
      description: "Payment credited to virtual account"
      payload:
        virtual_account_id: string
        transaction_id: string
        amount: money
        payer_reference: string

    - event_type: "RECONCILIATION_MATCHED"
      description: "Payment automatically reconciled"
      payload:
        virtual_account_id: string
        transaction_id: string
        invoice_id: string
        match_confidence: decimal
```

## Sources and References

### Industry Standards
- [ISO 20022 Message Definitions](https://www.iso20022.org/iso-20022-message-definitions) - camt.053 and related cash management messages
- [SWIFT gpi](https://www.swift.com/products/swift-gpi) - Cross-border payment tracking and transparency

### Bank Resources
- [JP Morgan Virtual Account Management](https://www.jpmorgan.com/payments/solutions/treasury/virtual-account-management) - VAM solutions and considerations
- [JP Morgan In-House Banking](https://www.jpmorgan.com/insights/treasury/treasury-management/in-house-banking-and-benefits-for-treasury) - IHB structure and benefits
- [JP Morgan Sweep Accounts](https://www.jpmorgan.com/insights/treasury/receivables/sweep-accounts-how-they-work-and-their-benefits-for-businesses) - Sweep account operations
- [Citi Virtual Accounts](https://www.citibank.com/tts/sa/videos/citi-virtual-accounts.html) - Citi's virtual account solution
- [Citi Treasury and Trade Solutions](https://www.citibank.com/tts/solutions/) - Comprehensive TTS offerings
- [Bank of America Currency Consolidation](https://business.bofa.com/en-us/content/currency-management-consolidation-strategies.html) - Notional pooling vs cash concentration
- [ING Multi-Currency Notional Pooling](https://www.ingwb.com/en/insights/innovation/orange-blog/multi-currency-notional-pooling-simplifies-global-liquidity-management) - MCNP implementation
- [Deutsche Bank ISO 20022](https://corporates.db.com/files/documents/in-focus/focus-topics/iso20022/camt-FactSheet-final-EN.pdf) - camt message overview

### Treasury Management Resources
- [Modern Treasury - Cash Pooling](https://www.moderntreasury.com/learn/cash-pooling) - Cash pooling fundamentals
- [Modern Treasury - Virtual Accounts](https://docs.moderntreasury.com/reconciliation/docs/virtual-account-use-cases) - Virtual account use cases
- [Ramp - Cash Pooling Guide](https://ramp.com/blog/cash-pooling) - Types and examples
- [Atlar - Cash Pooling Guide](https://www.atlar.com/guides/how-to-enable-growth-with-cash-pooling) - Practical implementation guide
- [Nomentia - Cash Pools and In-House Banks](https://www.nomentia.com/blog/everything-you-need-to-know-cash-pools-and-in-house-banks) - Comprehensive overview
- [Zanders - Pool Interest Rates](https://zandersgroup.com/en/insights/blog/how-to-set-cash-pool-and-in-house-bank-interest-rates) - Interest rate setting methodology

### System Documentation
- [Oracle Banking Liquidity Management](https://docs.oracle.com/cd/E86317_01/html/OBLM/OBLM04_Notional%20Pooling.htm) - Notional pooling implementation
- [PeopleSoft Cash Management](https://docs.oracle.com/cd/E16365_01/fscm91pbr0/eng/psbooks/ftcm/htm/ftcm09.htm) - Sweep structure configuration

### Regulatory and Tax
- [KPMG - Transfer Pricing in Cash Pooling](https://kpmg.com/kpmg-us/content/dam/kpmg/pdf/2025/what-are-common-transfer-pricing-pitfalls-in-cash-pooling-061225.pdf) - Transfer pricing considerations
- [NeuGroup - Cash Pooling Tax and Regulatory](https://www.neugroup.com/cash-pooling-a-refresher-on-the-effects-of-tax-and-regulatory-changes/) - Regulatory environment overview

## Open Questions

### Regulatory and Compliance
1. How should the system handle regulatory changes that affect pooling structures (e.g., new restrictions in specific jurisdictions)?
2. What audit trail requirements exist for sweep transactions and intercompany loans?
3. How should withholding tax be calculated and reported for cross-border interest payments?

### Technical Architecture
4. What is the optimal approach for real-time balance aggregation across multiple banking partners?
5. How should the system handle bank connectivity failures during sweep execution windows?
6. What reconciliation approach should be used when virtual account payments cannot be auto-matched?

### Business Logic
7. How should priority conflicts be resolved when multiple pools compete for the same account's liquidity?
8. What is the appropriate methodology for allocating advantage interest in complex multi-tier pool structures?
9. How should FX rates be locked for cross-currency sweeps to avoid execution risk?

### Integration
10. What is the migration path from legacy MT940/942 to ISO 20022 camt messages?
11. How should SWIFT gpi tracking be integrated with internal liquidity management systems?
12. What API standards should be adopted for multi-bank connectivity?

### Future Considerations
13. How might central bank digital currencies (CBDCs) impact liquidity management structures?
14. What role will real-time payment systems play in intraday liquidity optimization?
15. How can AI/ML be leveraged for predictive cash positioning and sweep optimization?
