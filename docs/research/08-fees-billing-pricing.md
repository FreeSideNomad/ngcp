# Fees, Billing & Pricing Domain

## Summary

The Fees, Billing & Pricing domain encompasses all aspects of how financial institutions charge for services, calculate fees, generate consolidated bills, and manage product pricing strategies. This domain is critical to bank profitability while significantly impacting customer experience and regulatory compliance.

Modern fee systems have evolved from simple flat-fee structures to sophisticated rules-based engines that support relationship pricing, tiered calculations, volume-based discounts, and promotional campaigns. The regulatory landscape continues to evolve, with recent changes to overdraft fee rules (though some were overturned) and increasing transparency requirements driving system modernization.

The domain intersects heavily with product configuration (defining fee schedules), account operations (triggering fee events), billing cycles (consolidating charges), and customer relationship management (relationship pricing and waivers). A well-designed fee and billing architecture must balance flexibility for business innovation with auditability for compliance and transparency for customer trust.

## Research Questions Addressed

### 1. How are fees calculated and when are they charged?

Fees are calculated using rules-based engines that evaluate transaction context, account state, relationship depth, and time-based criteria. Key calculation patterns include:

- **Flat fees**: Fixed amount regardless of transaction size (e.g., $35 overdraft fee)
- **Percentage-based**: Calculated as a percentage of transaction amount (e.g., 2.5% foreign transaction fee)
- **Tiered pricing**: Different rates apply to different volume bands cumulatively
- **Volume pricing**: Single rate applies based on total volume bracket
- **Minimum/maximum caps**: Floor and ceiling constraints on calculated fees

Timing of fee charges varies by type:
- **Real-time**: Transaction fees charged immediately at point of occurrence
- **End-of-day**: Overdraft and NSF fees assessed during nightly processing
- **End-of-cycle**: Monthly maintenance fees, interest charges at statement close
- **Event-driven**: Triggered by specific account events (closure, dormancy, etc.)
- **In arrears**: Usage-based fees billed after the usage period

### 2. What is the structure of consolidated billing across products?

Consolidated billing architecture follows a hub-and-spoke model where:

- Individual products (accounts, loans, cards) generate fee events
- Events are captured in a centralized billing system
- Bills are consolidated at customer or relationship level
- Invoices span multiple products, services, and time periods

Key architectural components include:
- **Rating Engine**: Applies pricing rules to usage and events
- **Invoicing Engine**: Generates consolidated bills across products
- **Payment Allocation**: Applies payments to outstanding charges
- **Multi-currency Support**: Handles fees in multiple currencies
- **Tax Integration**: Calculates and applies applicable taxes

Enterprise systems like Infor Complete Billing System (CBS) demonstrate the need for:
- Global integration across currencies, geographies, and languages
- 360-degree view of commercial accounts
- Deal management for complex pricing negotiations
- Seamless integration with core banking and ERP systems

### 3. How do product bundles affect pricing?

Product bundling impacts pricing through:

- **Mixed bundle pricing**: Higher margins on low-elasticity products offset by competitive pricing on high-elasticity products
- **Relationship discounts**: Reduced fees when customers hold multiple products
- **Cross-product waivers**: Fee waivers contingent on other product holdings
- **Package pricing**: Single price for a defined set of products/services

60% of consumers are open to bundling their finances, making this a significant revenue and retention strategy.

Examples of effective bundling:
- MUFG Union Bank: Customer-controlled checking account bundles
- KeyBank: Goal-oriented product bundles with milestone rewards
- Mortgage + furniture loan discounts

### 4. How are fee waivers and promotions modeled?

Fee waivers and promotions are modeled through:

**Eligibility Rules**:
- Balance thresholds (minimum balance waiver)
- Activity requirements (direct deposit, debit card usage)
- Relationship depth (number of products)
- Customer segment (age, loyalty tier, military status)
- Hardship criteria (first-time, natural disaster, etc.)

**Waiver Types**:
- Automatic: System-applied based on met criteria
- Discretionary: Agent-initiated with approval workflow
- Conditional: Tied to customer actions (promise-to-pay, full cure)
- Time-limited: Promotional periods with expiration

**Loyalty Program Integration**:
- Tiered benefits (Bank of America Preferred Rewards: Gold, Platinum, Diamond)
- Point redemption for fee credits
- Milestone-based rewards

## Key Findings

### Fee Types

#### Activity-Based Fees
Activity fees are charged when specific account activities occur:

| Fee Type | Trigger | Typical Amount | Calculation |
|----------|---------|----------------|-------------|
| ATM Out-of-Network | ATM withdrawal at non-network ATM | $4.86 average (2025) | Flat fee per transaction |
| Foreign Transaction | Transaction in non-base currency | 1-3% | Percentage of amount |
| Wire Transfer | Outgoing/incoming wire | $15-50 | Flat fee by type |
| Stop Payment | Stop payment request | $25-35 | Flat fee per request |
| Paper Statement | Paper statement delivery | $2-5/month | Flat recurring |
| Account Research | Research requests | $25+/hour | Hourly rate |

#### Recurring Fees (Monthly/Annual)
Fees charged on a scheduled basis regardless of specific activity:

| Fee Type | Frequency | Typical Amount | Waiver Conditions |
|----------|-----------|----------------|-------------------|
| Monthly Maintenance | Monthly | $5-25 | Min balance, direct deposit, linked accounts |
| Annual Card Fee | Annual | $0-550 | Premium card tiers only |
| Safe Deposit Box | Annual | $25-300 | Box size dependent |
| Dormant Account | Monthly | $5-15 | After inactivity period |
| Low Balance | Monthly | $10-15 | Below minimum threshold |

Average monthly maintenance fee: $5.47 for non-interest checking (Bankrate 2024).
Average minimum balance to waive: $469-$1,010 depending on account type.

#### Transaction Fees
Fees directly tied to transaction processing:

| Fee Type | Trigger | Typical Amount | Notes |
|----------|---------|----------------|-------|
| Excess Withdrawal | >6 savings withdrawals/month | $3-25 per transaction | Regulation D legacy |
| Returned Item | Deposited check returns | $10-35 | NSF from third party |
| Check Processing | Per check cleared | $0.10-0.50 | Business accounts |
| ACH Processing | Per ACH transaction | $0.10-1.50 | Varies by volume |

#### Penalty Fees
Fees charged as penalties for policy violations:

| Fee Type | Trigger | Typical Amount | Regulatory Notes |
|----------|---------|----------------|------------------|
| Overdraft (OD) | Transaction exceeds balance (covered) | $0-35 | New rules proposed: $5 cap option |
| NSF | Transaction exceeds balance (declined) | $0-35 | Many large banks eliminated |
| Late Payment | Loan/card payment after due date | $25-40 | Grace period required |
| Early Closure | Account closed within minimum period | $25-50 | Typically 90-180 days |
| Early Withdrawal | Term deposit broken early | Interest penalty | 90-180 days interest |

Key distinction: Overdraft fees mean transaction goes through (bank covers); NSF fees mean transaction bounces but fee still charged.

2024 consumer impact: Americans paid $12.1 billion in overdraft and NSF fees, averaging $367 per affected household. 80% of fees paid by 9% of consumers with >10 overdrafts/year.

#### Service Fees
Professional service and specialized processing fees:

| Fee Type | Trigger | Typical Amount |
|----------|---------|----------------|
| Account Closure | Closing account | $0-25 |
| Cashier's Check | Issuing official check | $8-15 |
| Notary Service | Notarization | $0-10 |
| Account Verification | Employment/income letters | $10-25 |
| Rush Delivery | Expedited card/checkbook | $15-50 |

### Fee Calculation Patterns

#### Flat Fees
Simple fixed amount applied uniformly:

```yaml
flat_fee:
  name: "Wire Transfer Outgoing Domestic"
  amount: 25.00
  currency: USD
  trigger: "wire_transfer_domestic_outbound"
  billing_timing: "immediate"
```

#### Percentage-Based
Fee calculated as percentage of base amount:

```yaml
percentage_fee:
  name: "Foreign Transaction Fee"
  rate: 0.03  # 3%
  base: "transaction_amount"
  currency: "transaction_currency"
  minimum: null
  maximum: null
  trigger: "foreign_currency_transaction"
```

#### Tiered Pricing
Progressive pricing where each tier has its own rate, and total is sum of all applicable tiers:

```yaml
tiered_pricing:
  name: "Transaction Volume Pricing"
  tiers:
    - tier: 1
      from_units: 0
      to_units: 100
      price_per_unit: 0.50
    - tier: 2
      from_units: 101
      to_units: 500
      price_per_unit: 0.35
    - tier: 3
      from_units: 501
      to_units: null  # unlimited
      price_per_unit: 0.20
  calculation: "cumulative"  # Sum all tier charges
```

Example calculation for 250 transactions:
- Tier 1: 100 x $0.50 = $50.00
- Tier 2: 150 x $0.35 = $52.50
- Total: $102.50

#### Volume-Based
Single rate determined by total volume bracket:

```yaml
volume_pricing:
  name: "Monthly ACH Volume"
  tiers:
    - tier: 1
      from_units: 0
      to_units: 50
      price_per_unit: 0.25
      price_format: "per_unit"
    - tier: 2
      from_units: 51
      to_units: 100
      price_per_unit: 0.20
      price_format: "per_unit"
    - tier: 3
      from_units: 101
      to_units: null
      price_per_unit: 0.15
      price_format: "per_unit"
  calculation: "volume"  # One rate applies to all units
```

Example calculation for 250 transactions:
- Falls in Tier 3 bracket
- Total: 250 x $0.15 = $37.50

#### Minimum/Maximum Caps
Constraints applied to calculated fees:

```yaml
capped_fee:
  name: "Interchange Fee"
  calculation:
    type: "percentage"
    rate: 0.015
    base: "transaction_amount"
  constraints:
    minimum: 0.25
    maximum: 5.00
  currency: USD
```

### Billing Architecture

#### Billing Cycles
Standard billing cycle configurations:

```yaml
billing_cycle:
  id: "monthly_standard"
  name: "Monthly Billing Cycle"
  frequency: "monthly"
  anchor_day: 1  # 1st of each month
  grace_period_days: 15
  late_fee_trigger: "grace_period_end"
  statement_generation: "cycle_end"
  payment_due: "grace_period_end"

billing_cycle_types:
  - id: "monthly"
    frequency_days: 30
    typical_use: ["checking", "savings", "credit_cards"]
  - id: "quarterly"
    frequency_days: 90
    typical_use: ["investment_accounts", "business_services"]
  - id: "annual"
    frequency_days: 365
    typical_use: ["subscriptions", "annual_fees"]
  - id: "on_demand"
    frequency_days: null
    typical_use: ["transaction_fees", "one_time_services"]
```

#### Consolidated Billing
Multi-product billing consolidation structure:

```yaml
consolidated_bill:
  id: "bill_2024_001"
  customer_id: "cust_12345"
  billing_period:
    start: "2024-01-01"
    end: "2024-01-31"

  line_items:
    - product: "checking_premium"
      account_id: "acct_001"
      charges:
        - type: "monthly_maintenance"
          amount: 0.00  # waived
          waiver_reason: "minimum_balance_met"
        - type: "atm_fees"
          quantity: 3
          unit_amount: 2.50
          amount: 7.50

    - product: "savings_high_yield"
      account_id: "acct_002"
      charges:
        - type: "monthly_maintenance"
          amount: 0.00  # waived
          waiver_reason: "linked_checking"

    - product: "credit_card_rewards"
      account_id: "card_001"
      charges:
        - type: "annual_fee"
          amount: 0.00  # waived first year
          waiver_reason: "promotional"
        - type: "foreign_transaction"
          quantity: 2
          base_amounts: [150.00, 75.00]
          rate: 0.03
          amount: 6.75

  summary:
    subtotal: 14.25
    tax: 0.00
    relationship_discount: -1.43  # 10%
    total_due: 12.82
    due_date: "2024-02-15"
```

#### Invoice Generation
Invoice generation workflow:

```yaml
invoice_generation:
  trigger: "billing_cycle_end"
  steps:
    - step: "collect_charges"
      source: ["fee_events", "recurring_fees", "usage_charges"]

    - step: "apply_pricing_rules"
      rules: ["relationship_pricing", "volume_discounts", "promotional"]

    - step: "calculate_waivers"
      evaluate: ["balance_waivers", "activity_waivers", "loyalty_waivers"]

    - step: "apply_taxes"
      rules: ["jurisdiction_based", "product_category"]

    - step: "generate_invoice"
      format: ["pdf", "electronic", "json"]

    - step: "deliver_invoice"
      channels: ["email", "portal", "mail"]

    - step: "schedule_collection"
      method: ["auto_debit", "payment_request"]
```

#### Payment Collection
Payment collection and allocation:

```yaml
payment_collection:
  methods:
    - type: "auto_debit"
      timing: "due_date"
      source: "linked_account"
      retry_on_failure: true
      retry_attempts: 3
      retry_interval_days: 3

    - type: "card_on_file"
      timing: "due_date"
      retry_on_failure: true

    - type: "manual_payment"
      channels: ["online", "mobile", "branch", "mail"]

  allocation_rules:
    priority:
      - "past_due_amounts"
      - "fees_and_penalties"
      - "interest_charges"
      - "principal"
    method: "fifo"  # First-in-first-out for age
```

### Product Pricing

#### Base Pricing
Standard product pricing configuration:

```yaml
product_pricing:
  product_id: "checking_premium"
  base_fees:
    monthly_maintenance:
      amount: 25.00
      currency: USD
      billing_frequency: "monthly"

  included_services:
    - "unlimited_transactions"
    - "online_banking"
    - "mobile_banking"
    - "bill_pay"
    - "e_statements"

  optional_services:
    paper_statements:
      fee: 3.00
      frequency: "monthly"
    overdraft_protection:
      fee: 12.50
      frequency: "monthly"
    safe_deposit_small:
      fee: 50.00
      frequency: "annual"
```

#### Relationship Pricing
Dynamic pricing based on customer relationship:

```yaml
relationship_pricing:
  tiers:
    - tier: "basic"
      qualification:
        total_deposits: { min: 0, max: 9999.99 }
      benefits:
        maintenance_fee_waiver: false
        atm_fee_rebates: 0
        interest_rate_bonus: 0.00

    - tier: "preferred"
      qualification:
        total_deposits: { min: 10000, max: 49999.99 }
      benefits:
        maintenance_fee_waiver: true
        atm_fee_rebates: 2  # per month
        interest_rate_bonus: 0.10  # 10 bps

    - tier: "premier"
      qualification:
        total_deposits: { min: 50000, max: 99999.99 }
      benefits:
        maintenance_fee_waiver: true
        atm_fee_rebates: 4
        interest_rate_bonus: 0.25
        free_wire_transfers: 2

    - tier: "private"
      qualification:
        total_deposits: { min: 100000, max: null }
      benefits:
        maintenance_fee_waiver: true
        atm_fee_rebates: "unlimited"
        interest_rate_bonus: 0.50
        free_wire_transfers: "unlimited"
        dedicated_banker: true

  calculation_basis:
    aggregation: "household"  # individual, household, business
    balance_type: "combined_average"  # average, minimum, current
    evaluation_frequency: "monthly"
```

#### Product Bundling
Bundle configuration and pricing:

```yaml
product_bundle:
  id: "family_banking_bundle"
  name: "Family Banking Package"

  required_products:
    - product: "checking_premium"
      count: 1
    - product: "savings_standard"
      count: 1

  optional_products:
    - product: "credit_card_basic"
      discount: 0.50  # 50% annual fee
    - product: "mortgage"
      discount: 0.25  # 25 bps rate reduction

  bundle_pricing:
    strategy: "component_discount"
    base_calculation: "sum_of_components"
    bundle_discount: 0.15  # 15% off total fees

  eligibility:
    customer_types: ["individual", "household"]
    minimum_tenure_months: 0

  benefits:
    - "single_statement"
    - "combined_balance_waiver"
    - "relationship_manager"
```

#### Promotional Pricing
Time-limited promotional offers:

```yaml
promotional_pricing:
  promotion_id: "new_account_2024_q1"
  name: "New Account Welcome Offer"

  eligibility:
    customer_type: "new"
    products: ["checking_premium", "checking_basic"]
    start_date: "2024-01-01"
    end_date: "2024-03-31"

  benefits:
    - type: "fee_waiver"
      fee: "monthly_maintenance"
      duration_months: 12

    - type: "cash_bonus"
      amount: 300.00
      conditions:
        - direct_deposit_amount: 1000.00
          within_days: 60
        - maintain_balance: 1500.00
          duration_days: 90

    - type: "rate_bonus"
      product: "savings_high_yield"
      bonus_rate: 0.50  # Additional 50 bps
      duration_months: 6

  tracking:
    enrollment_method: "automatic"
    progress_visibility: true
    notification_milestones: [30, 60, 90]
```

### Fee Waivers and Exceptions

#### Waiver Rules Configuration

```yaml
fee_waiver_rules:
  - rule_id: "minimum_balance_waiver"
    fee_types: ["monthly_maintenance"]
    conditions:
      - type: "balance_threshold"
        balance_type: "average_daily"
        threshold: 1500.00
        evaluation_period: "statement_cycle"
    application: "automatic"

  - rule_id: "direct_deposit_waiver"
    fee_types: ["monthly_maintenance"]
    conditions:
      - type: "transaction_activity"
        transaction_type: "direct_deposit"
        minimum_amount: 500.00
        frequency: "monthly"
    application: "automatic"

  - rule_id: "age_based_waiver"
    fee_types: ["monthly_maintenance", "overdraft"]
    conditions:
      - type: "customer_attribute"
        attribute: "age"
        operator: "less_than"
        value: 24
      - type: "customer_attribute"
        attribute: "age"
        operator: "greater_than"
        value: 65
    condition_logic: "or"
    application: "automatic"

  - rule_id: "linked_account_waiver"
    fee_types: ["monthly_maintenance"]
    conditions:
      - type: "relationship"
        linked_products: ["checking_premium"]
        link_type: "same_customer"
    application: "automatic"

  - rule_id: "hardship_waiver"
    fee_types: ["late_payment", "overdraft", "nsf"]
    conditions:
      - type: "customer_status"
        status: "hardship"
    application: "discretionary"
    approval_required: true
    max_per_year: 4
```

#### Discretionary Waiver Workflow

```yaml
discretionary_waiver:
  workflow:
    - step: "request"
      initiator: ["customer", "agent"]
      required_fields:
        - fee_type
        - reason
        - amount

    - step: "evaluate"
      checks:
        - waiver_history
        - customer_tenure
        - relationship_value
        - reason_validity

    - step: "approve"
      authority_matrix:
        - amount_max: 35.00
          approver: "frontline_agent"
        - amount_max: 100.00
          approver: "supervisor"
        - amount_max: 500.00
          approver: "branch_manager"
        - amount_max: null
          approver: "regional_manager"

    - step: "apply"
      actions:
        - reverse_fee
        - log_waiver
        - update_waiver_count

    - step: "notify"
      channels: ["in_app", "email"]
```

## Domain Model Elements

### Core Entities

```yaml
entities:
  FeeSchedule:
    description: "Defines a complete schedule of fees for a product"
    attributes:
      - id: string
      - name: string
      - effective_date: date
      - expiration_date: date
      - product_id: string
      - fee_items: FeeItem[]
      - status: enum[draft, active, expired]

  FeeItem:
    description: "Individual fee definition within a schedule"
    attributes:
      - id: string
      - fee_type: FeeType
      - calculation: FeeCalculation
      - triggers: FeeTrigger[]
      - waivers: WaiverRule[]
      - effective_period: DateRange

  FeeEvent:
    description: "Occurrence of a chargeable event"
    attributes:
      - id: string
      - account_id: string
      - fee_item_id: string
      - occurred_at: timestamp
      - base_amount: Money
      - calculated_amount: Money
      - waiver_applied: WaiverApplication
      - status: enum[pending, billed, waived, reversed]

  BillingCycle:
    description: "Definition of a billing period and timing"
    attributes:
      - id: string
      - name: string
      - frequency: enum[daily, weekly, monthly, quarterly, annual]
      - anchor_day: integer
      - grace_period_days: integer
      - statement_timing: enum[cycle_end, fixed_date]

  Invoice:
    description: "Consolidated bill for a billing period"
    attributes:
      - id: string
      - customer_id: string
      - billing_period: DateRange
      - line_items: InvoiceLineItem[]
      - subtotal: Money
      - adjustments: Adjustment[]
      - total_due: Money
      - due_date: date
      - status: enum[draft, issued, paid, overdue, void]

  PricingTier:
    description: "Customer relationship tier with associated benefits"
    attributes:
      - id: string
      - name: string
      - qualification_criteria: QualificationCriteria
      - benefits: TierBenefit[]
      - evaluation_frequency: enum[daily, monthly, quarterly]

  ProductBundle:
    description: "Package of products with combined pricing"
    attributes:
      - id: string
      - name: string
      - required_products: ProductRequirement[]
      - optional_products: ProductRequirement[]
      - bundle_discount: Discount
      - eligibility: EligibilityCriteria
```

### Value Objects

```yaml
value_objects:
  FeeCalculation:
    attributes:
      - type: enum[flat, percentage, tiered, volume]
      - amount: decimal  # for flat
      - rate: decimal  # for percentage
      - tiers: PricingTier[]  # for tiered/volume
      - minimum: Money
      - maximum: Money

  FeeTrigger:
    attributes:
      - event_type: string
      - conditions: Condition[]
      - timing: enum[immediate, end_of_day, cycle_end]

  WaiverRule:
    attributes:
      - id: string
      - conditions: Condition[]
      - condition_logic: enum[and, or]
      - application_type: enum[automatic, discretionary]
      - approval_level: string

  QualificationCriteria:
    attributes:
      - balance_threshold: Money
      - balance_type: enum[average, minimum, current, combined]
      - product_count: integer
      - tenure_months: integer
      - additional_conditions: Condition[]
```

### Aggregates

```yaml
aggregates:
  FeeScheduleAggregate:
    root: FeeSchedule
    entities: [FeeItem]
    invariants:
      - "Fee items must not overlap in effective periods for same fee type"
      - "Schedule effective date must be after all contained fee items"

  BillingAggregate:
    root: Invoice
    entities: [InvoiceLineItem, Payment]
    invariants:
      - "Total paid cannot exceed total due"
      - "Invoice cannot be voided after partial payment"

  CustomerPricingAggregate:
    root: CustomerPricing
    entities: [TierAssignment, BundleEnrollment, ActivePromotion]
    invariants:
      - "Customer can only be in one tier at a time"
      - "Promotions cannot overlap for same benefit type"
```

## Patterns Identified

### 1. Rules-Based Fee Engine Pattern
Externalize fee calculation logic from code into configurable rules:

```yaml
pattern: "rules_based_fee_engine"
description: "Separate fee calculation rules from execution"
components:
  - rule_repository: "Stores fee rules as data"
  - rule_evaluator: "Executes rules against context"
  - context_builder: "Assembles evaluation context"
  - result_handler: "Processes calculation results"
benefits:
  - "Business users can modify fees without code changes"
  - "Audit trail of rule changes"
  - "A/B testing of pricing strategies"
```

### 2. Relationship Pricing Pattern
Dynamic fee adjustment based on customer relationship depth:

```yaml
pattern: "relationship_pricing"
description: "Adjust pricing based on aggregate relationship"
components:
  - relationship_calculator: "Aggregates customer value"
  - tier_evaluator: "Determines applicable tier"
  - benefit_applicator: "Applies tier benefits to fees"
  - reevaluation_scheduler: "Triggers periodic recalculation"
```

### 3. Consolidated Billing Pattern
Aggregate charges across products into unified invoices:

```yaml
pattern: "consolidated_billing"
description: "Collect and consolidate charges from multiple sources"
components:
  - charge_collector: "Gathers billable events"
  - consolidation_engine: "Groups charges by customer/period"
  - invoice_generator: "Creates consolidated invoice"
  - delivery_orchestrator: "Delivers via multiple channels"
```

### 4. Waiver Authority Matrix Pattern
Hierarchical approval for discretionary fee waivers:

```yaml
pattern: "waiver_authority_matrix"
description: "Define approval authority based on waiver amount"
components:
  - authority_matrix: "Maps amounts to approval levels"
  - workflow_engine: "Routes requests to approvers"
  - audit_logger: "Records all waiver decisions"
  - limit_tracker: "Enforces waiver frequency limits"
```

### 5. Promotional Lifecycle Pattern
Manage time-bound promotional pricing:

```yaml
pattern: "promotional_lifecycle"
description: "Handle promotion enrollment, tracking, and expiration"
states:
  - available: "Promotion can be claimed"
  - enrolled: "Customer actively in promotion"
  - completed: "Benefits fully delivered"
  - expired: "Time limit reached"
  - forfeited: "Conditions not met"
```

## Sample YAML Configurations

### Complete Fee Schedule Example

```yaml
fee_schedule:
  id: "fs_checking_premium_2024"
  name: "Premium Checking Fee Schedule 2024"
  product_id: "checking_premium"
  effective_date: "2024-01-01"
  status: "active"

  fee_items:
    - id: "fi_monthly_maintenance"
      name: "Monthly Maintenance Fee"
      fee_type: "recurring"
      calculation:
        type: "flat"
        amount: 25.00
        currency: "USD"
      trigger:
        event: "statement_cycle_end"
        timing: "cycle_end"
      waivers:
        - rule_id: "wr_min_balance"
          conditions:
            - type: "balance"
              balance_type: "average_daily"
              operator: "gte"
              value: 15000.00
          application: "automatic"
        - rule_id: "wr_direct_deposit"
          conditions:
            - type: "activity"
              activity_type: "direct_deposit"
              operator: "gte"
              value: 500.00
              period: "monthly"
          application: "automatic"
        - rule_id: "wr_linked_mortgage"
          conditions:
            - type: "relationship"
              product_type: "mortgage"
              status: "active"
          application: "automatic"

    - id: "fi_overdraft"
      name: "Overdraft Fee"
      fee_type: "penalty"
      calculation:
        type: "flat"
        amount: 35.00
        currency: "USD"
      trigger:
        event: "overdraft_occurrence"
        timing: "end_of_day"
      constraints:
        max_per_day: 3
        max_daily_total: 105.00
      waivers:
        - rule_id: "wr_od_small_amount"
          conditions:
            - type: "transaction"
              attribute: "overdraft_amount"
              operator: "lte"
              value: 5.00
          application: "automatic"
        - rule_id: "wr_od_first_time"
          conditions:
            - type: "history"
              event_type: "overdraft"
              period_months: 12
              count: 0
          application: "automatic"

    - id: "fi_atm_out_of_network"
      name: "Out-of-Network ATM Fee"
      fee_type: "transaction"
      calculation:
        type: "flat"
        amount: 2.50
        currency: "USD"
      trigger:
        event: "atm_withdrawal"
        conditions:
          - attribute: "atm_network"
            operator: "not_in"
            value: ["bank_network", "allpoint", "moneypass"]
        timing: "immediate"
      waivers:
        - rule_id: "wr_atm_tier_rebate"
          conditions:
            - type: "relationship_tier"
              tier: ["preferred", "premier", "private"]
          application: "automatic"
          rebate_limits:
            preferred: 2
            premier: 4
            private: "unlimited"

    - id: "fi_wire_outgoing_domestic"
      name: "Outgoing Domestic Wire Transfer"
      fee_type: "transaction"
      calculation:
        type: "flat"
        amount: 25.00
        currency: "USD"
      trigger:
        event: "wire_transfer"
        conditions:
          - attribute: "direction"
            operator: "eq"
            value: "outbound"
          - attribute: "destination"
            operator: "eq"
            value: "domestic"
        timing: "immediate"

    - id: "fi_foreign_transaction"
      name: "Foreign Transaction Fee"
      fee_type: "transaction"
      calculation:
        type: "percentage"
        rate: 0.03
        base: "transaction_amount"
        minimum: 0.50
      trigger:
        event: "card_transaction"
        conditions:
          - attribute: "currency"
            operator: "ne"
            value: "USD"
        timing: "immediate"
```

### Billing Configuration Example

```yaml
billing_configuration:
  id: "bc_retail_standard"
  name: "Retail Banking Standard Billing"

  cycles:
    - id: "cycle_monthly"
      frequency: "monthly"
      anchor_type: "account_open_date"
      statement_generation:
        timing: "cycle_end"
        format: ["pdf", "json"]
        delivery: ["email", "portal"]
      payment_terms:
        due_days_after_statement: 21
        grace_period_days: 10
        late_fee_trigger: "grace_period_end"

  consolidation:
    enabled: true
    level: "customer"  # customer, household, business
    grouping:
      - by: "product_category"
        categories: ["deposit", "credit", "investment"]
      - by: "currency"

  collection:
    primary_method: "linked_account_debit"
    fallback_methods:
      - "card_on_file"
      - "payment_request"
    retry_policy:
      attempts: 3
      interval_days: 3
      escalation: "collections_queue"

  dunning:
    enabled: true
    schedule:
      - days_overdue: 1
        action: "email_reminder"
      - days_overdue: 7
        action: "sms_reminder"
      - days_overdue: 14
        action: "phone_call"
      - days_overdue: 30
        action: "collections_referral"
```

### Relationship Pricing Configuration

```yaml
relationship_pricing_program:
  id: "rpp_preferred_rewards"
  name: "Preferred Rewards Program"

  tiers:
    - id: "tier_gold"
      name: "Gold"
      qualification:
        combined_balance:
          minimum: 20000
          maximum: 49999.99
          account_types: ["checking", "savings", "cd", "investment"]
          calculation: "3_month_average"
      benefits:
        interest_bonus:
          savings: 0.05  # 5 bps
          cd: 0.05
        card_rewards_bonus: 0.25  # 25% more points
        fee_waivers:
          - "monthly_maintenance"
          - "overdraft"  # 1 per year
        atm_rebates:
          count: 2
          per: "month"
        dedicated_support: false

    - id: "tier_platinum"
      name: "Platinum"
      qualification:
        combined_balance:
          minimum: 50000
          maximum: 99999.99
          account_types: ["checking", "savings", "cd", "investment"]
          calculation: "3_month_average"
      benefits:
        interest_bonus:
          savings: 0.10
          cd: 0.10
        card_rewards_bonus: 0.50
        fee_waivers:
          - "monthly_maintenance"
          - "overdraft"  # 2 per year
          - "wire_transfer"  # 2 per month
        atm_rebates:
          count: 4
          per: "month"
        mortgage_rate_discount: 0.125  # 12.5 bps
        dedicated_support: false

    - id: "tier_diamond"
      name: "Diamond"
      qualification:
        combined_balance:
          minimum: 100000
          maximum: null
          account_types: ["checking", "savings", "cd", "investment"]
          calculation: "3_month_average"
      benefits:
        interest_bonus:
          savings: 0.20
          cd: 0.20
        card_rewards_bonus: 0.75
        fee_waivers:
          - "monthly_maintenance"
          - "overdraft"
          - "wire_transfer"
          - "foreign_transaction"
        atm_rebates:
          count: "unlimited"
        mortgage_rate_discount: 0.25
        auto_loan_rate_discount: 0.50
        dedicated_support: true
        priority_service: true

  evaluation:
    frequency: "monthly"
    effective_date: "first_of_next_month"
    grace_period_months: 3  # Before downgrade
    upgrade: "immediate"
    downgrade: "after_grace_period"
```

## Integration Points

### With Product Configuration
- Fee schedules are attached to product definitions
- Product bundles reference pricing configurations
- Product lifecycle events trigger fee events

### With Account Operations
- Transaction processing generates fee events
- Balance calculations feed waiver evaluations
- Account state changes trigger periodic fees

### With Customer Relationship
- Relationship depth calculations inform tier assignment
- Customer segments drive promotional eligibility
- Household linkages enable consolidated billing

### With General Ledger
- Fee revenue recognition entries
- Fee reversal/waiver entries
- Accrual entries for earned but unbilled fees

### With Regulatory Reporting
- Fee disclosure compliance
- Overdraft reporting requirements
- Consumer protection metrics

## Sources and References

1. [Federal Reserve Board - 2026 Payment Services Pricing](https://www.federalreserve.gov/newsevents/pressreleases/other20251204a.htm)
2. [Federal Reserve Financial Services - 2026 Fees and Payment System Enhancements](https://www.frbservices.org/news/fed360/issues/121625/general-2026-fees-payment-system-enhancements)
3. [EBSCO Research - Understanding Bank Fees](https://www.ebsco.com/research-starters/business-and-management/understanding-bank-fees)
4. [Empower - Overdraft Fees New Rules](https://www.empower.com/the-currency/money/overdraft-fees-new-rules-consumers-banks-news)
5. [BillingPlatform - Billing System Architecture](https://billingplatform.com/blog/billing-system-architecture-benefits-of-flexibility)
6. [Infor Complete Billing System](https://www.infor.com/products/complete-billing-system)
7. [Zuora - Tiered Pricing](https://knowledgecenter.zuora.com/Zuora_Billing/B_Set_up_Zuora_Billing/Build_products_and_prices/Charge_models_-_configure_any_pricing/CC_Tiered_pricing)
8. [Zuora - Volume Pricing](https://knowledgecenter.zuora.com/Zuora_Billing/B_Set_up_Zuora_Billing/Build_products_and_prices/Charge_models_-_configure_any_pricing/DD_Volume_pricing)
9. [Stripe - Recurring Pricing Models](https://docs.stripe.com/products-prices/pricing-models)
10. [SunTec Group - Effective Bundling Strategies for Modern Banking](https://www.suntecgroup.com/articles/the-bundling-dilemma-effective-bundling-strategies-for-modern-banking/)
11. [Coforge - Rise of Relationship-Based Pricing in Banking](https://www.coforge.com/what-we-know/blog/the-rise-of-relationship-based-pricing-in-banking)
12. [PaymentsJournal - How Rules-Based Fees Engines Drive Innovation](https://www.paymentsjournal.com/how-rules-based-fees-engines-drive-innovation/)
13. [Antavo - Financial Services Loyalty Programs](https://antavo.com/blog/financial-services-loyalty-programs/)
14. [Spinnaker Consulting - Optimizing Fee Waiver Programs](https://www.spinnakerconsultinggroup.com/insights/blog/optimizing-fee-waivers)
15. [Zuora - Billing Cycles Explained](https://www.zuora.com/glossary/billing-cycle/)
16. [Bankrate - Overdraft Fees vs NSF Fees](https://www.bankrate.com/banking/checking/overdraft-fees-vs-nsf-fees/)
17. [CFPB - Monthly Maintenance Fees](https://www.consumerfinance.gov/ask-cfpb/why-am-i-being-charged-a-monthly-maintenance-fee-for-my-bank-or-credit-union-account-en-2151/)
18. [FINTECHNA - Calculation Engines in Financial Services](https://www.fintechna.com/articles/calculation-engines-in-financial-services/)

## Open Questions

1. **Multi-Currency Fee Handling**: How should fees be calculated and displayed when accounts and transactions span multiple currencies? Should fees always be in account currency or transaction currency?

2. **Real-Time vs. Batch Fee Processing**: What is the right balance between real-time fee assessment (for immediate transparency) and batch processing (for efficiency and relationship-level calculations)?

3. **Fee Bundling Optimization**: How can the system recommend optimal product bundles based on customer usage patterns and fee history?

4. **Regulatory Fee Caps**: How should the system handle evolving regulatory caps (e.g., overdraft fee limits) that may vary by jurisdiction?

5. **Fee Transparency APIs**: What APIs should be exposed to enable customers to simulate fees before transactions and understand fee impacts?

6. **Machine Learning for Pricing**: How can ML models be integrated into the pricing engine for dynamic relationship pricing without creating bias or compliance issues?

7. **Cross-Border Billing Consolidation**: How should consolidated billing work for customers with accounts in multiple countries with different regulatory requirements?

8. **Fee Revenue Attribution**: How should fee revenue be attributed when multiple products or business units contribute to the fee event (e.g., card transaction with linked account overdraft)?

9. **Historical Fee Schedule Versioning**: How long should historical fee schedules be retained, and how should the system handle fee disputes referencing past schedules?

10. **Integration with Open Banking**: How should fee information be exposed through Open Banking APIs, and what level of detail is required for compliance?
