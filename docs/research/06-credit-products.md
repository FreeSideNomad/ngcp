# Credit Products Domain

## Summary

This research document provides comprehensive analysis of credit product modeling for a banking/financial platform. Credit products represent the lending side of financial services, encompassing various loan types from traditional mortgages and term loans to modern Buy-Now-Pay-Later (BNPL) offerings. Unlike deposit products where the institution owes the customer, credit products represent amounts owed by the customer to the institution.

Key characteristics of credit products include:
- **Principal disbursement and repayment tracking** - Managing the original loan amount and its gradual repayment
- **Interest accrual** - Calculating and tracking interest earned on outstanding balances
- **Fee management** - Origination fees, late fees, NSF fees, and prepayment penalties
- **Amortization schedules** - Structured repayment plans with varying calculation methods
- **Credit limits and utilization** - For revolving products like credit cards and lines of credit
- **Delinquency and collections** - Managing overdue accounts through defined bucket stages

The domain model must support both installment loans (fixed repayment schedules) and revolving credit (flexible borrowing within limits), each with distinct position types, events, and posting rules.

## Research Questions Addressed

### 1. How to model different amortization schedules?

Amortization schedules can be modeled using several calculation methods:

| Method | Principal Pattern | Payment Pattern | Use Cases |
|--------|------------------|-----------------|-----------|
| **Equal Payment (French)** | Increasing over time | Fixed monthly | Mortgages, auto loans |
| **Equal Principal** | Fixed amount | Decreasing over time | Commercial loans |
| **Balloon** | Minimal until maturity | Low regular + large final | Bridge loans, commercial |
| **Interest-Only** | Zero during I/O period | Interest only, then amortizing | Investment properties |
| **Revolving** | Variable based on usage | Minimum payment required | Credit cards, HELOCs |

Each schedule requires:
- **Schedule generation algorithm** - Calculates expected payments at origination
- **Recalculation triggers** - Handles prepayments, rate changes, missed payments
- **Day count convention** - 30/360, Actual/360, Actual/365
- **Payment allocation rules** - How payments apply to principal, interest, fees

### 2. What position types are needed for loans?

Credit products require multiple position types to track different monetary aspects:

| Position Type | Purpose | Sign Convention |
|---------------|---------|-----------------|
| **Principal Outstanding** | Remaining loan balance | Positive (asset to bank) |
| **Accrued Interest** | Interest earned but not yet due | Positive |
| **Interest Receivable** | Interest due and billed | Positive |
| **Fees Receivable** | Fees charged and due | Positive |
| **Late Fees** | Penalty for missed payments | Positive |
| **Escrow/Impound** | Property tax and insurance reserves | Positive |
| **Unapplied Payments** | Payments received but not yet allocated | Negative (liability) |
| **Deferred Origination Fees** | Fees to be amortized over loan life | Negative |

### 3. How do credit cards differ from installment loans?

| Aspect | Credit Cards | Installment Loans |
|--------|--------------|-------------------|
| **Structure** | Revolving line | Fixed term, fixed amount |
| **Principal** | Variable, up to limit | Fixed at origination |
| **Payments** | Minimum + optional | Scheduled fixed amount |
| **Interest** | On average daily balance | On scheduled outstanding |
| **Grace Period** | 21+ days if paid in full | None typically |
| **Multiple APRs** | Purchase, cash advance, balance transfer | Single rate (fixed or variable) |
| **Credit Limit** | Yes, with utilization tracking | No (loan amount fixed) |
| **Billing Cycle** | Monthly statement | Payment schedule |

### 4. What events drive credit product posting rules?

Key events for credit products include:

**Origination Events:**
- Loan approval and booking
- Disbursement (full or partial)
- Origination fee assessment

**Periodic Events:**
- Daily interest accrual
- Monthly billing/statement generation
- Payment due date processing
- Escrow disbursement (mortgages)

**Payment Events:**
- Payment received
- Payment applied (waterfall allocation)
- Payment reversal (NSF/returned)
- Payoff/early termination

**Delinquency Events:**
- Payment past due (30/60/90+ DPD)
- Late fee assessment
- Bucket transitions
- Charge-off

**Adjustment Events:**
- Rate reset (for ARMs)
- Credit limit change
- Fee waiver
- Loan modification

## Key Findings

### Credit Product Types

#### Term Loans

Term loans are the most straightforward credit product with fixed terms:

```yaml
term_loan:
  characteristics:
    - Fixed principal amount at origination
    - Defined term (e.g., 36, 48, 60 months)
    - Regular payment schedule (monthly, bi-weekly)
    - Amortizing principal with interest

  common_types:
    - Personal loans
    - Auto loans
    - Equipment financing
    - Small business loans

  key_attributes:
    - original_principal: decimal
    - interest_rate: decimal (annual)
    - term_months: integer
    - payment_frequency: enum
    - amortization_method: enum
    - day_count_convention: enum
```

#### Mortgages

Mortgages are long-term secured loans with additional complexity:

```yaml
mortgage:
  characteristics:
    - Long term (15, 20, 30 years typical)
    - Secured by real property
    - Escrow/impound for taxes and insurance
    - May have variable rate (ARM)
    - Subject to MISMO data standards

  special_features:
    escrow:
      - Property tax reserves
      - Homeowners insurance
      - PMI (private mortgage insurance)
      - HOA fees (sometimes)

    rate_types:
      fixed: Rate constant for loan life
      arm_5_1: Fixed 5 years, adjusts annually
      arm_5_6: Fixed 5 years, adjusts semi-annually
      arm_7_1: Fixed 7 years, adjusts annually
      arm_10_1: Fixed 10 years, adjusts annually

  rate_index_options:
    - SOFR (Secured Overnight Financing Rate)
    - Treasury Constant Maturity (TCM)
    - Moving Treasury Average (MTA)
    # Note: LIBOR discontinued June 2023
```

#### Credit Cards

Credit cards are revolving credit products with unique characteristics:

```yaml
credit_card:
  characteristics:
    - Revolving credit line
    - Variable balance within limit
    - Multiple APR types
    - Grace period on purchases
    - Minimum payment required

  position_types:
    purchase_balance: Current purchases
    cash_advance_balance: Cash withdrawals
    balance_transfer_balance: Transferred amounts
    interest_balance: Accrued interest
    fee_balance: Fees assessed

  apr_types:
    purchase_apr:
      description: Standard rate for purchases
      grace_period: 21-30 days if paid in full
    cash_advance_apr:
      description: Higher rate, no grace period
      typical_premium: 5-10% above purchase APR
    balance_transfer_apr:
      description: May have promotional rate
      transfer_fee: 3-5% of amount
    penalty_apr:
      description: Applied after missed payments
      typical_rate: 29.99%

  billing_cycle:
    duration: 20-45 days
    statement_date: End of cycle
    due_date: 21-25 days after statement
    grace_period: Statement date to due date

  minimum_payment_calculation:
    methods:
      - Percentage of balance (1-3%)
      - Greater of percentage or fixed amount ($25-35)
      - Balance + new charges + fees + past due
    includes:
      - Past due amounts
      - Over-limit amounts
      - Fees and interest
```

#### Buy-Now-Pay-Later (BNPL)

BNPL represents a modern, simplified credit product:

```yaml
bnpl:
  characteristics:
    - Point-of-sale financing
    - Short-term (typically 6 weeks)
    - Interest-free for pay-in-4 model
    - Merchant-funded (via fees)
    - Individual underwriting per transaction

  common_structures:
    pay_in_4:
      installments: 4
      frequency: Bi-weekly (every 2 weeks)
      interest: 0%
      first_payment: At checkout
      example:
        purchase_amount: 200.00
        installment: 50.00
        duration: 6 weeks

    longer_term:
      installments: 6-36 months
      interest: Variable (0-36% APR)
      larger_purchases: true

  fee_structure:
    interest: None for pay-in-4
    late_fee: Yes, varies by provider
    merchant_fee: 2-8% of transaction

  key_differences:
    - No revolving balance
    - Minimal credit check (soft pull)
    - Higher approval rates
    - Lower default rates (~1% vs 4% credit cards)
```

#### Lines of Credit

Lines of credit bridge installment and revolving products:

```yaml
line_of_credit:
  types:
    personal_loc:
      description: Unsecured personal borrowing
      typical_limit: $5,000 - $100,000

    heloc:
      description: Home Equity Line of Credit
      secured_by: Home equity
      typical_limit: Up to 85% of equity
      phases:
        draw_period: 5-10 years (borrow and repay)
        repayment_period: 10-20 years (repay only)

    business_loc:
      description: Business operating line
      typical_limit: Varies by revenue

  characteristics:
    - Credit limit established at origination
    - Borrow as needed within limit
    - Interest only on outstanding balance
    - Minimum payment required
    - May convert to term loan
```

### Position Types for Credit

#### Principal

```yaml
principal_positions:
  original_principal:
    description: Initial loan amount
    use: Reference for calculations

  principal_outstanding:
    description: Remaining principal balance
    calculation: Original - paid principal
    events:
      increase: Disbursement, capitalization
      decrease: Payment, write-off

  principal_past_due:
    description: Principal portion overdue
    triggers_delinquency: true
```

#### Accrued Interest

```yaml
interest_positions:
  accrued_interest:
    description: Interest earned, not yet due
    accrual_frequency: Daily
    capitalization: May add to principal

  interest_receivable:
    description: Interest billed and due
    source: Transferred from accrued at billing

  interest_past_due:
    description: Interest portion overdue
    triggers_delinquency: true
```

Interest accrual uses day count conventions:

| Convention | Days in Month | Days in Year | Common Use |
|------------|---------------|--------------|------------|
| **30/360** | 30 | 360 | Mortgages, corporate bonds |
| **Actual/365** | Actual | 365 | US Treasury, consumer loans |
| **Actual/360** | Actual | 360 | Commercial loans, money market |

**Calculation Examples (4% annual rate, $100,000 balance, January):**

| Convention | Daily Rate | Days | Monthly Interest |
|------------|------------|------|------------------|
| 30/360 | 0.0111% | 30 | $333.33 |
| Actual/365 | 0.0110% | 31 | $339.73 |
| Actual/360 | 0.0111% | 31 | $344.44 |

#### Fees

```yaml
fee_positions:
  origination_fee:
    description: Upfront processing fee
    calculation: 1-10% of loan amount
    recognition: Deferred and amortized

  late_fee:
    description: Penalty for missed payment
    calculation:
      - Flat amount ($5-$30)
      - Percentage of payment (5%)
    trigger: Payment past grace period

  nsf_fee:
    description: Returned payment fee
    calculation: $10-$50 per occurrence
    trigger: Payment returned for insufficient funds

  prepayment_penalty:
    description: Fee for early payoff
    types:
      soft: Only on refinance
      hard: Any early payoff
    calculation_methods:
      - Percentage of balance (1-5%)
      - Months of interest (3-12 months)
      - Sliding scale (decreases over time)
```

#### Penalties

```yaml
penalty_positions:
  late_fee_balance:
    description: Outstanding late fees
    accrual_rule: Per missed payment

  penalty_interest:
    description: Higher rate on delinquent accounts
    trigger: Extended delinquency
    typical_rate: Contract rate + 2-5%

  collection_fees:
    description: Recovery costs
    trigger: Account in collections
```

#### Escrow (for mortgages)

```yaml
escrow_positions:
  escrow_balance:
    description: Funds held for tax/insurance

  escrow_components:
    property_tax:
      collection: 1/12 of annual tax monthly
      disbursement: When tax bill due

    homeowners_insurance:
      collection: 1/12 of annual premium monthly
      disbursement: Annual renewal

    pmi:
      description: Private Mortgage Insurance
      trigger: LTV > 80%
      collection: Monthly premium
      removal: When LTV < 78%

    flood_insurance:
      trigger: Property in flood zone

  cushion:
    description: Reserve buffer
    maximum: 2 months (1/6 of annual per RESPA)

  annual_analysis:
    purpose: Adjust monthly amount
    handles: Shortage, surplus, refund
```

### Amortization Patterns

#### Equal Principal

```yaml
equal_principal:
  description: Fixed principal, declining interest

  calculation:
    principal_payment: original_principal / number_of_payments
    interest_payment: outstanding_balance * periodic_rate
    total_payment: principal_payment + interest_payment

  pattern:
    - Early payments: Higher (more interest)
    - Later payments: Lower (less interest)
    - Principal portion: Constant

  example:
    loan_amount: 120000
    term_months: 12
    annual_rate: 12%
    monthly_principal: 10000
    month_1_interest: 1200  # 120000 * 0.01
    month_1_total: 11200
    month_12_interest: 100  # 10000 * 0.01
    month_12_total: 10100
```

#### Equal Payment (French)

```yaml
equal_payment:
  description: Fixed payment, varying principal/interest split

  calculation:
    pmt: P * [r(1+r)^n] / [(1+r)^n - 1]
    where:
      P: Principal
      r: Periodic interest rate
      n: Number of payments

  pattern:
    - Early payments: More interest, less principal
    - Later payments: Less interest, more principal
    - Total payment: Constant (except possibly last)

  example:
    loan_amount: 120000
    term_months: 360  # 30 years
    annual_rate: 6%
    monthly_rate: 0.5%
    monthly_payment: 719.46
    month_1_split:
      interest: 600.00  # 120000 * 0.005
      principal: 119.46
    month_360_split:
      interest: 3.58
      principal: 715.88
```

#### Balloon

```yaml
balloon:
  description: Small payments with large final payment

  variations:
    interest_only_balloon:
      regular_payments: Interest only
      balloon: Full principal

    partial_amortization:
      amortization_term: 30 years (calculation)
      actual_term: 7 years (payment)
      balloon: Remaining principal at term

  example:
    loan_amount: 100000
    interest_rate: 6%
    term: 7 years
    amortized_over: 30 years
    monthly_payment: 599.55  # Based on 30-year amortization
    balloon_amount: 91086.00  # Remaining after 7 years
```

#### Interest-Only

```yaml
interest_only:
  description: Interest payments, then amortizing

  structure:
    io_period: 5-10 years typically
    amortizing_period: Remaining term

  calculation:
    io_payment: principal * periodic_rate
    amortizing_payment: Standard PMT formula for remaining term

  example:
    loan_amount: 500000
    total_term: 30 years
    io_period: 10 years
    annual_rate: 6%
    io_monthly_payment: 2500  # Interest only
    amortizing_payment: 3597  # Years 11-30
```

#### Revolving

```yaml
revolving:
  description: Variable balance with minimum payments

  characteristics:
    - No fixed schedule
    - Balance fluctuates with usage
    - Minimum payment required monthly

  minimum_payment:
    calculation:
      method_1: Percentage of balance (1-3%)
      method_2: Greater of percentage or minimum ($25-35)
      method_3: Full new charges + 1% of carried balance

  interest_calculation:
    method: Average Daily Balance
    daily_rate: APR / 365
    monthly_interest: daily_rate * average_balance * days_in_cycle
```

### Payment Allocation Rules

Payment waterfall defines the order in which payments are applied:

```yaml
payment_waterfall:
  description: Priority order for allocating payments

  standard_order:
    1: Past due amounts (by age, oldest first)
    2: Current fees
    3: Current interest
    4: Current principal
    5: Future amounts (prepayment)

  alternative_orders:
    interest_first:
      order: [interest, fees, principal]
      use: Standard consumer loans

    fees_first:
      order: [fees, interest, principal]
      use: Some commercial loans

    principal_first:
      order: [principal, interest, fees]
      use: Borrower-favorable terms

  credit_card_rules:
    minimum_payment:
      allocation: Issuer discretion
      common: Lowest rate balance first

    excess_payment:
      allocation: Highest rate balance first
      regulation: CARD Act requirement

  horizontal_vs_vertical:
    horizontal:
      description: Prioritize by due date (oldest first)
      use: Standard loan servicing

    vertical:
      description: Prioritize by component type
      use: Specialized products
```

### Credit Limits and Utilization

```yaml
credit_limit_management:
  limit_types:
    approved_limit:
      description: Maximum authorized borrowing
      set_at: Origination or limit change

    temporary_limit:
      description: Short-term increase
      duration: Typically 30-90 days

    sublimits:
      description: Limits within limits
      examples:
        - Cash advance limit (subset of total)
        - Balance transfer limit

  utilization_tracking:
    calculation: current_balance / credit_limit

    thresholds:
      low: < 10% (optimal for credit score)
      moderate: 10-30% (acceptable)
      high: 30-50% (concerning)
      critical: > 50% (negative impact)

    reporting:
      frequency: Daily or monthly
      bureau_reporting: Monthly snapshot

  available_credit:
    calculation: credit_limit - current_balance

    real_time_updates:
      increase: Payment posted
      decrease: Transaction authorized
      pending: Authorization holds

  limit_changes:
    increase_triggers:
      - Customer request (with review)
      - Automatic (based on behavior)
      - Product upgrade

    decrease_triggers:
      - Risk assessment change
      - Account inactivity
      - Customer request
      - Regulatory requirement
```

### Delinquency Management

```yaml
delinquency_buckets:
  description: Days Past Due (DPD) categorization

  standard_buckets:
    current:
      dpd_range: 0
      status: Performing

    bucket_1:
      dpd_range: 1-29
      status: Early delinquency
      actions:
        - Soft reminder
        - SMS/email notification

    bucket_2:
      dpd_range: 30-59
      status: 30+ DPD
      actions:
        - Late fee assessment
        - Phone contact
        - Payment arrangement offer

    bucket_3:
      dpd_range: 60-89
      status: 60+ DPD
      actions:
        - Escalated collection efforts
        - Credit bureau reporting
        - Account review

    bucket_4:
      dpd_range: 90-119
      status: 90+ DPD (Severely Delinquent)
      actions:
        - Intensive collection
        - Legal review
        - IFRS 9 Stage 3 classification

    bucket_5:
      dpd_range: 120+
      status: Default/Charge-off candidate
      actions:
        - Charge-off consideration
        - Third-party collection
        - Legal action

  roll_rate_analysis:
    description: Percentage moving between buckets

    metrics:
      roll_forward: Accounts worsening
      roll_back: Accounts curing
      static: Accounts unchanged

    example:
      bucket_1_to_2: 15% roll rate
      bucket_2_to_3: 25% roll rate
      bucket_3_to_4: 40% roll rate

  accounting_implications:
    stage_1:
      description: Performing loans
      provision: 12-month expected loss

    stage_2:
      description: Significant increase in credit risk
      provision: Lifetime expected loss
      trigger: 30+ DPD or other indicators

    stage_3:
      description: Credit impaired
      provision: Lifetime expected loss
      trigger: 90+ DPD, restructured, etc.
```

### Posting Rules for Credit Products

```yaml
posting_rules:
  loan_origination:
    description: Book new loan
    entries:
      - debit: loan_receivable
        credit: cash_disbursed
        amount: principal_amount

      - debit: cash_received
        credit: deferred_origination_fee
        amount: origination_fee
        condition: if fee collected upfront

  daily_interest_accrual:
    description: Recognize interest earned
    entries:
      - debit: interest_receivable
        credit: interest_income
        amount: daily_interest

  payment_received:
    description: Apply customer payment
    entries:
      - debit: cash
        credit: unapplied_payments
        amount: payment_amount

  payment_applied:
    description: Allocate payment per waterfall
    entries:
      - debit: unapplied_payments
        credit: late_fees_receivable
        amount: late_fee_portion

      - debit: unapplied_payments
        credit: interest_receivable
        amount: interest_portion

      - debit: unapplied_payments
        credit: loan_receivable
        amount: principal_portion

  late_fee_assessment:
    description: Charge late fee
    entries:
      - debit: late_fees_receivable
        credit: late_fee_income
        amount: late_fee_amount

  nsf_payment:
    description: Reverse returned payment
    entries:
      - debit: loan_receivable
        credit: cash
        amount: payment_amount
        note: Reverses original payment application

      - debit: nsf_fee_receivable
        credit: nsf_fee_income
        amount: nsf_fee

  charge_off:
    description: Write off uncollectible
    entries:
      - debit: allowance_for_loan_losses
        credit: loan_receivable
        amount: principal_outstanding

      - debit: interest_write_off
        credit: interest_receivable
        amount: interest_outstanding

  escrow_collection:
    description: Collect escrow portion of payment
    entries:
      - debit: cash
        credit: escrow_liability
        amount: escrow_portion

  escrow_disbursement:
    description: Pay property tax or insurance
    entries:
      - debit: escrow_liability
        credit: cash
        amount: disbursement_amount
```

## Domain Model Elements

### Core Entities

```yaml
entities:
  CreditProduct:
    description: Template for credit offerings
    attributes:
      - product_id: string
      - product_name: string
      - product_type: enum [TERM_LOAN, MORTGAGE, CREDIT_CARD, BNPL, LOC]
      - min_amount: decimal
      - max_amount: decimal
      - min_term: integer (months)
      - max_term: integer (months)
      - interest_rate_type: enum [FIXED, VARIABLE]
      - base_rate: decimal
      - margin: decimal
      - rate_index: enum [SOFR, TREASURY, PRIME, NONE]
      - amortization_method: enum
      - day_count_convention: enum
      - payment_frequency: enum
      - grace_period_days: integer
      - late_fee_config: LateFeeConfig
      - prepayment_penalty_config: PrepaymentConfig
      - fee_schedule: list[FeeConfig]
      - position_types: list[PositionType]
      - posting_rules: list[PostingRule]

  CreditAccount:
    description: Individual customer credit account
    attributes:
      - account_id: string
      - customer_id: string
      - product_id: string
      - status: enum [PENDING, ACTIVE, DELINQUENT, CLOSED, CHARGED_OFF]
      - origination_date: date
      - maturity_date: date
      - original_principal: decimal
      - current_principal: decimal
      - interest_rate: decimal
      - credit_limit: decimal (for revolving)
      - available_credit: decimal (for revolving)
      - current_dpd: integer
      - delinquency_bucket: enum
      - next_payment_date: date
      - next_payment_amount: decimal
      - positions: list[Position]
      - schedule: RepaymentSchedule

  RepaymentSchedule:
    description: Expected payment schedule
    attributes:
      - schedule_id: string
      - account_id: string
      - version: integer
      - generated_date: datetime
      - installments: list[ScheduledInstallment]

  ScheduledInstallment:
    description: Individual scheduled payment
    attributes:
      - installment_number: integer
      - due_date: date
      - principal_due: decimal
      - interest_due: decimal
      - fees_due: decimal
      - escrow_due: decimal
      - total_due: decimal
      - principal_paid: decimal
      - interest_paid: decimal
      - fees_paid: decimal
      - escrow_paid: decimal
      - status: enum [SCHEDULED, PARTIAL, PAID, OVERDUE]

  Position:
    description: Individual balance component
    attributes:
      - position_id: string
      - account_id: string
      - position_type: enum
      - balance: decimal
      - effective_date: date
      - accrual_rate: decimal (if applicable)

  PaymentWaterfall:
    description: Payment allocation configuration
    attributes:
      - waterfall_id: string
      - product_id: string
      - allocation_order: list[AllocationStep]

  AllocationStep:
    description: Single step in waterfall
    attributes:
      - priority: integer
      - position_type: enum
      - allocation_method: enum [FIFO, LIFO, PRO_RATA]
```

### Configuration Entities

```yaml
configuration_entities:
  InterestRateConfig:
    attributes:
      - rate_type: enum [FIXED, VARIABLE, HYBRID]
      - base_rate: decimal
      - margin: decimal
      - index_id: string
      - floor_rate: decimal
      - ceiling_rate: decimal
      - reset_frequency: enum
      - reset_day: integer
      - lookback_days: integer

  FeeConfig:
    attributes:
      - fee_type: enum
      - calculation_method: enum [FLAT, PERCENTAGE, TIERED]
      - amount: decimal
      - percentage: decimal
      - minimum: decimal
      - maximum: decimal
      - trigger_event: string
      - waivable: boolean

  LateFeeConfig:
    attributes:
      - grace_period_days: integer
      - fee_type: enum [FLAT, PERCENTAGE]
      - amount: decimal
      - percentage: decimal
      - cap: decimal

  PrepaymentConfig:
    attributes:
      - penalty_type: enum [NONE, SOFT, HARD]
      - calculation: enum [PERCENTAGE, MONTHS_INTEREST, SLIDING]
      - percentage: decimal
      - months_interest: integer
      - sliding_scale: list[SlidingStep]
      - lockout_period_months: integer

  EscrowConfig:
    attributes:
      - required: boolean
      - components: list[EscrowComponent]
      - cushion_months: integer
      - analysis_frequency: enum [ANNUAL, SEMI_ANNUAL]
```

## Patterns Identified

### 1. Schedule Generation Pattern

```yaml
pattern: schedule_generation
description: Generate repayment schedule at origination

components:
  - ScheduleGenerator (interface)
  - EqualPaymentGenerator
  - EqualPrincipalGenerator
  - BalloonGenerator
  - InterestOnlyGenerator

workflow:
  1. Accept loan parameters
  2. Calculate periodic rate from annual rate
  3. Apply day count convention
  4. Generate installment list
  5. Store schedule with version
  6. Link to account

triggers_for_regeneration:
  - Prepayment received
  - Rate reset (ARM)
  - Loan modification
  - Payment holiday
  - Capitalization event
```

### 2. Interest Accrual Pattern

```yaml
pattern: daily_interest_accrual
description: Calculate and post interest daily

workflow:
  1. Get accounts with outstanding balance
  2. For each account:
     a. Determine applicable rate
     b. Apply day count convention
     c. Calculate daily interest
     d. Update accrued interest position
     e. Create posting entries
  3. Handle rate changes mid-period

considerations:
  - Business day vs calendar day
  - Compounding frequency
  - Non-accrual status (for impaired loans)
```

### 3. Payment Waterfall Pattern

```yaml
pattern: payment_waterfall
description: Allocate payment across positions

workflow:
  1. Receive payment amount
  2. Create unapplied payment position
  3. Load waterfall configuration
  4. For each priority level:
     a. Calculate amount due for position type
     b. Allocate minimum of (available, due)
     c. Reduce available amount
     d. Update position balances
     e. Create posting entries
  5. Handle remaining amount (prepayment or hold)

variations:
  - Horizontal (by due date)
  - Vertical (by component type)
  - Credit card (minimum vs excess)
```

### 4. Delinquency Tracking Pattern

```yaml
pattern: delinquency_bucket_management
description: Track and transition delinquency status

workflow:
  1. Daily job runs for all accounts
  2. Calculate days past due
  3. Determine current bucket
  4. Compare to previous bucket
  5. If transition:
     a. Update account status
     b. Apply bucket-specific actions
     c. Create delinquency event
     d. Trigger notifications
  6. Update roll rate metrics

actions_by_bucket:
  bucket_1: [reminder_notification]
  bucket_2: [late_fee, phone_queue, credit_reporting]
  bucket_3: [collection_escalation, account_review]
  bucket_4: [legal_review, charge_off_evaluation]
```

### 5. Credit Limit Management Pattern

```yaml
pattern: credit_limit_utilization
description: Real-time available credit tracking

workflow:
  authorization_request:
    1. Receive transaction amount
    2. Check available credit
    3. If sufficient, create auth hold
    4. Reduce available credit
    5. Return approval

  authorization_settlement:
    1. Match to existing auth
    2. Release auth hold
    3. Post transaction to balance
    4. Recalculate available credit

  payment_posting:
    1. Post payment to balance
    2. Increase available credit
    3. Update utilization percentage
```

## Sample YAML Configurations

### Personal Term Loan Product

```yaml
product:
  id: PERSONAL_LOAN_001
  name: Personal Term Loan
  type: TERM_LOAN

  amount_limits:
    minimum: 1000.00
    maximum: 50000.00

  term_options:
    minimum_months: 12
    maximum_months: 60
    allowed_terms: [12, 24, 36, 48, 60]

  interest:
    type: FIXED
    base_rate: 8.99
    rate_range:
      minimum: 6.99
      maximum: 24.99
    day_count: ACTUAL_365

  amortization:
    method: EQUAL_PAYMENT
    payment_frequency: MONTHLY

  fees:
    origination:
      type: PERCENTAGE
      rate: 3.00
      minimum: 50.00
      maximum: 500.00
      collection: DEDUCTED_FROM_PROCEEDS

    late_payment:
      grace_period_days: 15
      type: GREATER_OF
      flat_amount: 25.00
      percentage: 5.00
      cap: 50.00

    nsf:
      amount: 25.00

  prepayment:
    penalty: NONE

  positions:
    - type: PRINCIPAL_OUTSTANDING
      initial: loan_amount
    - type: ACCRUED_INTEREST
      initial: 0
    - type: INTEREST_RECEIVABLE
      initial: 0
    - type: FEES_RECEIVABLE
      initial: 0
    - type: LATE_FEES
      initial: 0

  waterfall:
    payment_order:
      - priority: 1
        position: LATE_FEES
      - priority: 2
        position: FEES_RECEIVABLE
      - priority: 3
        position: INTEREST_RECEIVABLE
      - priority: 4
        position: PRINCIPAL_OUTSTANDING
```

### Fixed Rate Mortgage Product

```yaml
product:
  id: MORTGAGE_FIXED_30
  name: 30-Year Fixed Rate Mortgage
  type: MORTGAGE

  amount_limits:
    minimum: 50000.00
    maximum: 2000000.00

  term:
    months: 360

  interest:
    type: FIXED
    day_count: THIRTY_360

  amortization:
    method: EQUAL_PAYMENT
    payment_frequency: MONTHLY

  escrow:
    required_conditions:
      - ltv_above: 80
      - loan_type: [FHA, VA]
    components:
      - type: PROPERTY_TAX
        disbursement: SEMI_ANNUAL
      - type: HOMEOWNERS_INSURANCE
        disbursement: ANNUAL
      - type: PMI
        condition: ltv_above_80
        removal: ltv_below_78
    cushion_months: 2

  fees:
    origination:
      type: POINTS
      range: [0, 3]

    late_payment:
      grace_period_days: 15
      type: PERCENTAGE
      rate: 5.00

  prepayment:
    penalty: NONE  # Standard for conforming loans

  positions:
    - type: PRINCIPAL_OUTSTANDING
    - type: ACCRUED_INTEREST
    - type: INTEREST_RECEIVABLE
    - type: ESCROW_BALANCE
    - type: ESCROW_TAX_RESERVE
    - type: ESCROW_INSURANCE_RESERVE
    - type: ESCROW_PMI_RESERVE
    - type: LATE_FEES

  posting_rules:
    - event: MONTHLY_PAYMENT
      entries:
        - debit: CASH
          credit: UNAPPLIED_PAYMENT
        - debit: UNAPPLIED_PAYMENT
          credit: ESCROW_BALANCE
          amount: escrow_portion
        - debit: UNAPPLIED_PAYMENT
          credit: INTEREST_RECEIVABLE
          amount: interest_portion
        - debit: UNAPPLIED_PAYMENT
          credit: PRINCIPAL_OUTSTANDING
          amount: principal_portion
```

### Credit Card Product

```yaml
product:
  id: CREDIT_CARD_REWARDS
  name: Rewards Credit Card
  type: CREDIT_CARD

  credit_limits:
    minimum: 500.00
    maximum: 25000.00
    initial_determination: CREDIT_SCORE_BASED

  interest:
    purchase_apr:
      type: VARIABLE
      index: PRIME
      margin: 12.99
      range: [15.99, 25.99]

    cash_advance_apr:
      margin_above_purchase: 5.00

    balance_transfer_apr:
      promotional: 0.00
      promotional_period_months: 15
      standard_margin: 12.99

    penalty_apr:
      rate: 29.99
      trigger: 60_days_past_due
      cure_conditions:
        - on_time_payments: 6

    day_count: ACTUAL_365

  billing:
    cycle_length_days: 30
    grace_period_days: 25
    due_date_after_statement: 25

  minimum_payment:
    calculation: GREATER_OF
    percentage: 2.00
    minimum_dollars: 25.00
    includes:
      - past_due_amounts
      - over_limit_amounts
      - fees

  fees:
    annual_fee:
      amount: 95.00
      waived_first_year: true

    cash_advance:
      type: GREATER_OF
      percentage: 5.00
      minimum: 10.00

    balance_transfer:
      type: PERCENTAGE
      rate: 3.00
      minimum: 5.00

    foreign_transaction:
      percentage: 0.00  # No foreign transaction fee

    late_payment:
      type: TIERED
      tiers:
        - balance_up_to: 100
          fee: 0
        - balance_up_to: 1000
          fee: 29.00
        - balance_above: 1000
          fee: 40.00

    over_limit:
      type: OPT_IN_ONLY
      fee: 35.00

    returned_payment:
      amount: 40.00

  positions:
    - type: PURCHASE_BALANCE
    - type: CASH_ADVANCE_BALANCE
    - type: BALANCE_TRANSFER_BALANCE
    - type: ACCRUED_PURCHASE_INTEREST
    - type: ACCRUED_CASH_ADVANCE_INTEREST
    - type: ACCRUED_BALANCE_TRANSFER_INTEREST
    - type: FEES_BALANCE
    - type: AVAILABLE_CREDIT

  waterfall:
    minimum_payment:
      - priority: 1
        position: FEES_BALANCE
      - priority: 2
        position: ACCRUED_CASH_ADVANCE_INTEREST
      - priority: 3
        position: ACCRUED_PURCHASE_INTEREST
      - priority: 4
        position: LOWEST_APR_BALANCE

    excess_payment:
      allocation: HIGHEST_APR_FIRST
      regulation: CARD_ACT_2009
```

### Buy-Now-Pay-Later Product

```yaml
product:
  id: BNPL_PAY_IN_4
  name: Pay in 4
  type: BNPL

  amount_limits:
    minimum: 35.00
    maximum: 1500.00

  structure:
    installments: 4
    frequency: BI_WEEKLY
    first_payment: AT_CHECKOUT

  interest:
    type: NONE
    rate: 0.00

  fees:
    late_payment:
      grace_period_days: 0
      type: FLAT
      amount: 7.00
      cap_per_order: 25.00

    reprocessing:
      amount: 0.00

  merchant_fees:
    percentage: 4.00
    fixed_per_transaction: 0.30

  underwriting:
    credit_check: SOFT_PULL
    factors:
      - previous_bnpl_history
      - purchase_amount
      - merchant_category

  positions:
    - type: INSTALLMENT_1_DUE
    - type: INSTALLMENT_2_DUE
    - type: INSTALLMENT_3_DUE
    - type: INSTALLMENT_4_DUE
    - type: LATE_FEES

  schedule_example:
    purchase_amount: 200.00
    installment_amount: 50.00
    schedule:
      - installment: 1
        due_date: checkout
        amount: 50.00
      - installment: 2
        due_date: checkout + 14 days
        amount: 50.00
      - installment: 3
        due_date: checkout + 28 days
        amount: 50.00
      - installment: 4
        due_date: checkout + 42 days
        amount: 50.00
```

### Adjustable Rate Mortgage (5/6 ARM)

```yaml
product:
  id: MORTGAGE_ARM_5_6
  name: 5/6 ARM Mortgage
  type: MORTGAGE

  amount_limits:
    minimum: 50000.00
    maximum: 1500000.00

  term:
    months: 360

  interest:
    type: HYBRID

    initial_period:
      type: FIXED
      duration_months: 60

    adjustment_period:
      frequency_months: 6
      index: SOFR_30_DAY_AVG
      margin: 2.75

    caps:
      initial_adjustment: 2.00
      periodic_adjustment: 1.00
      lifetime: 5.00
      floor: margin  # Cannot go below margin

    lookback:
      days: 45

    day_count: THIRTY_360

  amortization:
    method: EQUAL_PAYMENT
    payment_frequency: MONTHLY
    recalculation: AT_EACH_ADJUSTMENT

  escrow:
    required: true
    components:
      - PROPERTY_TAX
      - HOMEOWNERS_INSURANCE
    cushion_months: 2

  rate_adjustment_notice:
    days_before: 210  # 7 months as required

  conversion_option:
    available: true
    window_years: [2, 5]
    fee: 250.00

  positions:
    - type: PRINCIPAL_OUTSTANDING
    - type: ACCRUED_INTEREST
    - type: INTEREST_RECEIVABLE
    - type: ESCROW_BALANCE
    - type: LATE_FEES

  events:
    - trigger: RATE_RESET_DATE
      actions:
        - FETCH_INDEX_RATE
        - CALCULATE_NEW_RATE
        - APPLY_CAPS
        - REGENERATE_SCHEDULE
        - SEND_RATE_CHANGE_NOTICE
```

## Integration Points

### External System Integrations

```yaml
integrations:
  credit_bureaus:
    purpose: Credit reporting and inquiry
    systems:
      - Experian
      - Equifax
      - TransUnion
    data_exchanged:
      outbound:
        - Account status
        - Balance
        - Payment history
        - Delinquency status
      inbound:
        - Credit scores
        - Credit reports

  rate_indexes:
    purpose: Variable rate calculations
    sources:
      - Federal Reserve (SOFR)
      - Treasury rates
      - Prime rate publications
    frequency: Daily

  property_data:
    purpose: Mortgage valuations
    providers:
      - Appraisal management companies
      - AVM services
    data: Property valuations, comparables

  payment_processors:
    purpose: Payment collection
    types:
      - ACH
      - Card networks
      - Wire transfers
    events:
      - Payment initiated
      - Payment settled
      - Payment returned

  escrow_disbursement:
    purpose: Tax and insurance payments
    recipients:
      - County tax offices
      - Insurance companies
    integration: Batch or real-time

  collections_agencies:
    purpose: Third-party collections
    trigger: Charge-off or severe delinquency
    data_shared:
      - Account details
      - Balance
      - Contact information
      - Payment history

  regulatory_reporting:
    purpose: Compliance reporting
    reports:
      - HMDA (mortgage data)
      - Call reports
      - CECL/IFRS 9 provisions
```

### Internal Module Integrations

```yaml
internal_integrations:
  general_ledger:
    events:
      - Loan booking
      - Interest accrual
      - Payment posting
      - Fee assessment
      - Provision adjustment
      - Charge-off

  customer_module:
    data:
      - Customer demographics
      - Contact preferences
      - Related accounts

  document_management:
    documents:
      - Loan agreements
      - Disclosure forms
      - Statements
      - Correspondence

  notification_service:
    triggers:
      - Payment due reminder
      - Payment received
      - Late payment notice
      - Rate change notice
      - Statement available

  reporting_module:
    reports:
      - Portfolio aging
      - Delinquency trends
      - Roll rates
      - Provision adequacy
```

## Sources and References

### Amortization and Loan Calculations
- [French Amortization Method - Antonio Alcocer](https://www.antonioalcocer.com/how-to-solve-a-banking-loan-french-method/)
- [Loan Amortization Formula Approach - eCampus Ontario](https://ecampusontario.pressbooks.pub/financemath/chapter/4-3-loan-amortization-formula-approach/)
- [Long Term Loan Repayment Methods - Colorado State University](https://extension.colostate.edu/resource/long-term-loan-repayment-methods/)
- [Amortization Calculator - Wikipedia](https://en.wikipedia.org/wiki/Amortization_calculator)

### Day Count Conventions
- [30/360 vs Actual/360 vs Actual/365 - PropertyMetrics](https://propertymetrics.com/blog/30-360-vs-actual-360-vs-actual-365/)
- [Day Count Convention Guide - NetGain](https://www.netgain.tech/blog/day-count-conventions)
- [Interest Rate Conventions in Loan Calculations - Rundit](https://rundit.com/blog/understanding-interest-rate-conventions-in-loan-calculations/)
- [Day Count Convention - Wikipedia](https://en.wikipedia.org/wiki/Day_count_convention)

### Credit Card Processing
- [How Credit Card Interest Works - Capital One](https://www.capitalone.com/learn-grow/money-management/calculate-credit-card-interest/)
- [Credit Card Grace Period - CFPB](https://www.consumerfinance.gov/ask-cfpb/what-is-a-grace-period-for-a-credit-card-en-47/)
- [How Minimum Payment is Calculated - Experian](https://www.experian.com/blogs/ask-experian/how-is-your-credit-card-minimum-payment-calculated/)
- [Billing Cycle Overview - Corporate Finance Institute](https://corporatefinanceinstitute.com/resources/commercial-lending/billing-cycle/)

### Apache Fineract
- [Apache Fineract Functionalities - Fineract Academy](https://fineract-academy.com/fineract-functionalities/)
- [Apache Fineract Documentation](https://fineract.apache.org/docs/current/)
- [Variable Installment Loans - Apache Fineract Wiki](https://cwiki.apache.org/confluence/display/FINERACT/Variable+Installment+Loans)
- [Fineract CN Loans Portfolio](https://cwiki.apache.org/confluence/display/FINERACT/Fineract+CN+Loans+Portfolio)

### MISMO Mortgage Standards
- [MISMO Standards & Resources](https://www.mismo.org/standards-resources)
- [MISMO Dataset Specifications](https://www.mismo.org/standards-resources/residential-specifications/datasets)
- [MISMO V3.0 User Guide - Fannie Mae](https://singlefamily.fanniemae.com/media/18196/display)
- [MISMO Wikipedia](https://en.wikipedia.org/wiki/MISMO)

### Payment Waterfall
- [Payment Waterfall Application - LoanPro](https://help.loanpro.io/en_US/logging-payments/payment-waterfall-application-loan)
- [What is a Payment Waterfall - Finley CMS](https://www.finleycms.com/blog/what-is-a-payment-waterfall)
- [Repayment Collection - Mambu](https://support.mambu.com/docs/repayment-collection)
- [Waterfall Payment - InvestingAnswers](https://investinganswers.com/dictionary/w/waterfall-payment)

### Buy-Now-Pay-Later
- [What is BNPL - CFPB](https://www.consumerfinance.gov/ask-cfpb/what-is-a-buy-now-pay-later-bnpl-loan-en-2119/)
- [BNPL Platforms for Businesses - Stripe](https://stripe.com/guides/buy-now-pay-later)
- [Buy Now Pay Later - TransUnion](https://www.transunion.com/buy-now-pay-later)
- [BNPL Explainer - Mastercard](https://www.mastercard.com/news/perspectives/2022/buy-now-pay-later-explainer-installments/)

### Delinquency Management
- [Collection Management - LendFoundry](https://lendfoundry.com/solutions/loan-servicing-software/collection-management/)
- [Calculating DPD in Finance - Precisa](https://precisa.in/blog/calculating-dpd-in-finance/)
- [Roll Rate Analysis - ListenData](https://www.listendata.com/2019/09/roll-rate-analysis.html)
- [Understanding Delinquency Cycles - United Solutions](https://www.unitedsolutions.coop/blog/entry/understanding-delinquency-cycles)

### Fees and Penalties
- [Loan Origination Fees - NerdWallet](https://www.nerdwallet.com/personal-loans/learn/what-is-an-origination-fee)
- [Prepayment Penalty - CFPB](https://www.consumerfinance.gov/ask-cfpb/what-is-a-prepayment-penalty-en-1957/)
- [NSF Fees Explained - Newrez](https://www.newrez.com/blog/self-help-articles/what-are-nonsufficient-funds-nsf-fees-and-how-can-i-avoid-them/)

### Interest Rates and ARM
- [SOFR in Adjustable Rate Mortgages - NY Fed](https://www.newyorkfed.org/medialibrary/Microsites/arrc/files/2019/ARRC-SOFR-indexed-ARM-Whitepaper.pdf)
- [LIBOR to SOFR Transition - Carrington Mortgage](https://info.carringtonmortgage.com/information-center/libor-to-sofr-change-for-adjustable-rate-mortgages)
- [Guide to ARMs - HSH.com](https://www.hsh.com/mortgage/guide-to-adjustable-rate-mortgages.html)

### Escrow/Impound Accounts
- [Escrow Account - CFPB](https://www.consumerfinance.gov/ask-cfpb/what-is-an-escrow-or-impound-account-en-140/)
- [Impound Account Calculations - Glen Oaks Escrow](https://glenoaksescrow.com/calculating-the-amount-for-an-impound-account-how-does-it-work/)
- [Escrow Regulations - CFPB 1024.17](https://www.consumerfinance.gov/rules-policy/regulations/1024/17/)

## Open Questions

1. **Schedule Versioning Strategy**: How should we handle multiple versions of repayment schedules when modifications occur? Should historical schedules be preserved for audit purposes?

2. **Multi-Currency Lending**: How should the model accommodate loans denominated in different currencies, including FX rate handling for repayments?

3. **Islamic Finance Products**: How can the model support Shariah-compliant lending products (Murabaha, Ijara, Musharaka) that avoid interest?

4. **Promotional Rate Handling**: What's the best approach for managing promotional APR periods that expire and revert to standard rates?

5. **Syndicated Loans**: How should the model handle loans with multiple lenders sharing portions of the principal?

6. **Cross-Collateralization**: How to model loans secured by multiple assets or collateral pools?

7. **Bankruptcy and Forbearance**: What position types and events are needed to handle Chapter 7/13 bankruptcy or COVID-style forbearance programs?

8. **Real-Time vs Batch Processing**: Should interest accrual and delinquency calculations run in real-time or batch? What are the trade-offs?

9. **Grace Period Variations**: How to handle different grace period rules across jurisdictions (some states mandate specific grace periods)?

10. **Reward/Cashback Integration**: For credit cards, how should rewards programs integrate with the core credit product model?

11. **Recourse vs Non-Recourse**: How to model the distinction between recourse and non-recourse loans for collections and charge-off processes?

12. **Co-Borrower and Guarantor Modeling**: How should the model represent multiple parties responsible for a single loan?
