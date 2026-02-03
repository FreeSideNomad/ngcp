# Deposit Products Domain

## Summary

Deposit products form the foundation of retail and commercial banking, representing the primary mechanism through which banks gather funds from customers. This research examines the domain modeling requirements for deposit accounts including chequing/current accounts, savings accounts, fixed-term deposits (certificates of deposit), and money market accounts.

The key insight from this research is that deposit products, despite their apparent simplicity, require sophisticated modeling of position types, interest calculation patterns, and lifecycle state management. Unlike credit products where the bank is the creditor, deposit products represent liabilities to the bank where the customer is the creditor. This fundamental difference affects accounting treatment, interest direction, and regulatory requirements.

A configuration-driven approach to deposit products enables banks to rapidly create new product variants by combining position types, interest tiers, fee structures, and lifecycle rules without custom code development. This aligns with modern core banking architectures like Thought Machine Vault, where product behavior is defined through configurable smart contracts rather than hardcoded logic.

## Research Questions Addressed

### 1. What position types are needed for deposit accounts?

**Finding**: Deposit accounts require multiple position types to track different value categories:

| Position Type | Description | Applicable To |
|---------------|-------------|---------------|
| **CURRENT_BALANCE** | Principal deposited and available | All deposit types |
| **AVAILABLE_BALANCE** | Balance minus holds and pending debits | All deposit types |
| **ACCRUED_INTEREST** | Interest earned but not yet capitalized | All interest-bearing |
| **CAPITALIZED_INTEREST** | Interest added to principal | All interest-bearing |
| **PENDING_DEPOSITS** | Deposits awaiting clearing | Chequing, savings |
| **PENDING_WITHDRAWALS** | Authorized but unsettled withdrawals | Chequing, savings |
| **HOLD_AMOUNT** | Funds on hold for various reasons | All deposit types |
| **MATURED_PRINCIPAL** | Principal at maturity for term deposits | Fixed-term only |
| **MATURED_INTEREST** | Interest at maturity for term deposits | Fixed-term only |
| **OVERDRAFT_BALANCE** | Negative balance (if overdraft enabled) | Chequing only |
| **OVERDRAFT_INTEREST** | Interest on overdraft (liability to customer) | Chequing only |

The distinction between `ACCRUED_INTEREST` and `CAPITALIZED_INTEREST` is critical for proper accounting and interest-on-interest calculations (compounding).

### 2. How are interest accrual and capitalization modeled?

**Finding**: Interest calculation involves three separate concerns that must be configured independently:

**Day Count Conventions**:
- **Actual/365 (Fixed)**: Actual days in period / 365 (ignores leap year)
- **Actual/360**: Actual days / 360 (favors the bank, higher effective rate)
- **30/360**: Assumes 30-day months, 360-day years (simplest to calculate)
- **Actual/Actual**: Actual days / actual days in year (most accurate)

**Accrual Methods**:
- **Daily Balance Method**: Interest = (Daily Rate x Daily Balance) summed over period
- **Average Daily Balance**: Interest = Rate x Average(Daily Balances) x Time
- **Minimum Balance**: Interest = Rate x Minimum Balance in period x Time
- **Tiered Balance**: Different rates apply to different balance bands

**Capitalization Frequencies**:
- Daily (rare for deposits)
- Monthly (most common for savings)
- Quarterly
- Semi-annually
- Annually
- At maturity only (term deposits)

**Interest Calculation Formula**:
```
Daily Accrued Interest = (Annual Rate / Day Count Denominator) x Position Balance

Example (Actual/365):
Rate: 4.5% annual
Balance: $10,000
Daily Interest: (0.045 / 365) x $10,000 = $1.2329
```

### 3. What events trigger posting rules in deposit accounts?

**Finding**: Deposit account events fall into three categories:

**Transaction Events** (External triggers):
| Event | Posting Rule Result |
|-------|---------------------|
| DEPOSIT_RECEIVED | Credit CURRENT_BALANCE, Debit Bank Cash Position |
| WITHDRAWAL_REQUESTED | Debit CURRENT_BALANCE, Credit Bank Cash Position |
| TRANSFER_IN | Credit CURRENT_BALANCE, Debit Source Account |
| TRANSFER_OUT | Debit CURRENT_BALANCE, Credit Target Account |
| CHECK_DEPOSITED | Credit PENDING_DEPOSITS (then CURRENT after clearing) |
| CHECK_CLEARED | Debit PENDING_DEPOSITS, Credit CURRENT_BALANCE |
| CHECK_RETURNED | Debit PENDING_DEPOSITS, Credit Suspense (or reverse) |
| HOLD_PLACED | Debit AVAILABLE_BALANCE, Credit HOLD_AMOUNT |
| HOLD_RELEASED | Debit HOLD_AMOUNT, Credit AVAILABLE_BALANCE |

**Scheduled Events** (Time-based triggers):
| Event | Posting Rule Result |
|-------|---------------------|
| INTEREST_ACCRUAL | Credit ACCRUED_INTEREST (memo position) |
| INTEREST_CAPITALIZATION | Debit ACCRUED_INTEREST, Credit CURRENT_BALANCE |
| FEE_ASSESSMENT | Debit CURRENT_BALANCE, Credit Fee Income |
| DORMANCY_CHECK | Status change if no activity in period |
| MATURITY_REACHED | State transition for term deposits |
| STATEMENT_GENERATION | Read-only event, no posting |

**Lifecycle Events** (Status transitions):
| Event | Posting Rule Result |
|-------|---------------------|
| ACCOUNT_OPENED | Initialize positions at zero |
| ACCOUNT_ACTIVATED | Enable transaction processing |
| ACCOUNT_DORMANT | Suspend interest (in some jurisdictions) |
| ACCOUNT_REACTIVATED | Resume interest calculation |
| ACCOUNT_MATURED | Lock for term deposits, await instructions |
| ACCOUNT_CLOSED | Zero out all positions, final interest |

### 4. How do maturity and rollover work for term deposits?

**Finding**: Term deposit lifecycle is more complex than demand deposits:

**Maturity Processing**:
1. Calculate final interest up to maturity date
2. Capitalize all accrued interest
3. Transition state to MATURED
4. Notify customer (regulatory requirement: 20+ days before maturity in US)
5. Begin grace period (typically 7-10 calendar days)
6. Execute maturity instruction (or default action)

**Maturity Instructions** (Configurable per product and account):
| Instruction | Behavior |
|-------------|----------|
| REINVEST_ALL | Roll principal + interest into new term at current rate |
| REINVEST_PRINCIPAL | Roll principal only, transfer interest to linked account |
| TRANSFER_TO_SAVINGS | Transfer entire balance to linked savings account |
| WITHDRAW | Make funds available for withdrawal (or mail check) |
| HOLD_AT_MATURITY | Hold balance at reduced rate until customer decides |

**Rollover Configuration**:
```yaml
rollover_config:
  default_instruction: REINVEST_ALL
  new_term_selection: SAME_TERM  # or SPECIFIC_TERM, CUSTOMER_SELECTED
  rate_selection: CURRENT_MARKET_RATE  # or PROMOTIONAL_RATE, LOYALTY_RATE
  notification_days: 30
  grace_period_days: 10
  grace_period_rate: 0.001  # Reduced rate during grace period
  auto_rollover_limit: 3  # Maximum automatic rollovers
```

## Key Findings

### Deposit Product Types

#### Chequing/Current Accounts

Chequing accounts are demand deposit accounts designed for frequent transactions with full liquidity. Key characteristics:

- **Unlimited transactions** (though some have monthly limits)
- **Check writing capability** with check clearing workflow
- **Debit card access** for point-of-sale and ATM transactions
- **Low or no interest** (historically due to regulations)
- **Overdraft capability** (optional feature with credit element)
- **Monthly maintenance fees** (often waivable with minimum balance)

**Chequing-Specific Position Types**:
- PENDING_DEBITS: Authorized debit card transactions not yet settled
- OVERDRAFT_USED: Current overdraft utilization
- OVERDRAFT_AVAILABLE: Remaining overdraft capacity

**Sample Chequing Product Configuration**:
```yaml
product_type:
  id: "prod_chequing_basic"
  name: "Basic Chequing Account"
  category: deposit
  sub_category: demand_deposit

  position_types:
    - id: "pos_current"
      name: "Current Balance"
      balance_type: credit  # Positive = liability to bank
      is_primary: true
    - id: "pos_available"
      name: "Available Balance"
      balance_type: credit
      is_derived: true
      calculation: "pos_current - pos_pending - pos_holds"
    - id: "pos_pending"
      name: "Pending Transactions"
      balance_type: credit
    - id: "pos_holds"
      name: "Holds"
      balance_type: credit
    - id: "pos_overdraft"
      name: "Overdraft Balance"
      balance_type: debit  # Positive = asset to bank (customer owes)

  interest_config:
    enabled: false  # Non-interest bearing

  overdraft_config:
    enabled: true
    limit_type: fixed
    default_limit: 500.00
    interest_rate: 0.1999  # 19.99% APR on overdraft
    day_count: actual_365

  fees:
    - id: "fee_monthly"
      name: "Monthly Maintenance"
      amount: 12.00
      frequency: monthly
      waiver_conditions:
        - minimum_balance: 1500.00
        - direct_deposit_amount: 500.00
    - id: "fee_overdraft"
      name: "Overdraft Fee"
      amount: 35.00
      trigger: overdraft_occurrence
      daily_limit: 3
    - id: "fee_nsf"
      name: "NSF Fee"
      amount: 35.00
      trigger: nsf_occurrence
```

#### Savings Accounts

Savings accounts are interest-bearing demand deposits with some transaction limitations designed to encourage saving:

- **Interest-bearing** with daily accrual, monthly/quarterly capitalization
- **Limited transactions** (Regulation D in US previously limited to 6/month)
- **No check writing** (typically)
- **Tiered interest rates** based on balance levels
- **Lower fees** than chequing

**Sample Savings Product Configuration**:
```yaml
product_type:
  id: "prod_savings_tiered"
  name: "High-Yield Savings Account"
  category: deposit
  sub_category: savings

  position_types:
    - id: "pos_current"
      name: "Current Balance"
      balance_type: credit
      is_primary: true
    - id: "pos_accrued_interest"
      name: "Accrued Interest"
      balance_type: credit
      is_memo: true  # Not part of available balance until capitalized
    - id: "pos_available"
      name: "Available Balance"
      balance_type: credit
      is_derived: true
      calculation: "pos_current"

  interest_config:
    enabled: true
    accrual_method: daily_balance
    day_count: actual_365
    capitalization_frequency: monthly
    capitalization_day: last_business_day

    rate_structure:
      type: tiered
      tiers:
        - min_balance: 0
          max_balance: 9999.99
          rate: 0.0050  # 0.50% APY
        - min_balance: 10000.00
          max_balance: 99999.99
          rate: 0.0200  # 2.00% APY
        - min_balance: 100000.00
          max_balance: null  # No upper limit
          rate: 0.0350  # 3.50% APY

    tiering_method: whole_balance  # vs split_balance
    # whole_balance: entire balance earns rate of highest tier reached
    # split_balance: each tier earns its own rate (more complex)

  transaction_limits:
    - type: withdrawal
      period: monthly
      max_count: 6
      excess_fee: 10.00
    - type: transfer_out
      period: monthly
      max_count: 6
      excess_fee: 10.00

  minimum_balance:
    to_open: 100.00
    to_earn_interest: 100.00
    to_avoid_fee: 300.00

  fees:
    - id: "fee_below_minimum"
      name: "Below Minimum Balance Fee"
      amount: 5.00
      frequency: monthly
      condition: "average_daily_balance < 300.00"
```

#### Fixed-Term Deposits (Certificates of Deposit)

Fixed-term deposits lock funds for a specified period in exchange for higher interest rates:

- **Fixed term** ranging from 7 days to 10 years
- **Higher rates** than savings accounts
- **Early withdrawal penalties** (typically forfeiture of some interest)
- **Fixed or variable rates** depending on product type
- **Maturity instructions** for automatic rollover or transfer

**Sample Term Deposit Product Configuration**:
```yaml
product_type:
  id: "prod_term_deposit_12m"
  name: "12-Month Certificate of Deposit"
  category: deposit
  sub_category: term_deposit

  position_types:
    - id: "pos_principal"
      name: "Principal Balance"
      balance_type: credit
      is_primary: true
    - id: "pos_accrued_interest"
      name: "Accrued Interest"
      balance_type: credit
      is_memo: true
    - id: "pos_matured_amount"
      name: "Matured Amount"
      balance_type: credit
      only_at_maturity: true

  term_config:
    duration: 12
    duration_unit: months
    minimum_deposit: 1000.00
    maximum_deposit: 250000.00  # FDIC limit

  interest_config:
    enabled: true
    rate_type: fixed  # Rate locked at opening
    accrual_method: daily_balance
    day_count: actual_365

    capitalization_options:
      - frequency: at_maturity  # Simple interest
      - frequency: monthly      # Compound monthly
      - frequency: quarterly    # Compound quarterly
    default_capitalization: monthly

    rate_schedule:
      # Rates based on deposit amount at time of opening
      - min_amount: 1000.00
        max_amount: 9999.99
        rate: 0.0450  # 4.50% APY
      - min_amount: 10000.00
        max_amount: 99999.99
        rate: 0.0475  # 4.75% APY
      - min_amount: 100000.00
        max_amount: 250000.00
        rate: 0.0500  # 5.00% APY

  early_withdrawal:
    allowed: true
    penalty_type: interest_forfeiture
    penalty_amount: 90  # Days of interest forfeited
    minimum_holding_period: 7  # Days before any withdrawal allowed
    partial_withdrawal_allowed: false

  maturity_config:
    notification_days: 21
    grace_period_days: 10
    grace_period_rate: 0.0010  # 0.10% during grace period

    default_instruction: REINVEST_ALL
    available_instructions:
      - REINVEST_ALL
      - REINVEST_PRINCIPAL
      - TRANSFER_TO_SAVINGS
      - WITHDRAW

  rollover_config:
    new_term: same  # Same term length on rollover
    rate_selection: current_market
    max_auto_rollovers: null  # Unlimited
```

#### Money Market Accounts

Money market accounts are hybrid products combining features of savings and chequing accounts:

- **Higher interest rates** than regular savings
- **Check writing capability** (limited)
- **Tiered rates** with higher rates at higher balances
- **Higher minimum balances** required
- **FDIC/CDIC insured** (unlike money market funds)

**Sample Money Market Product Configuration**:
```yaml
product_type:
  id: "prod_money_market_premium"
  name: "Premium Money Market Account"
  category: deposit
  sub_category: money_market

  position_types:
    - id: "pos_current"
      name: "Current Balance"
      balance_type: credit
      is_primary: true
    - id: "pos_accrued_interest"
      name: "Accrued Interest"
      balance_type: credit
      is_memo: true
    - id: "pos_available"
      name: "Available Balance"
      balance_type: credit
      is_derived: true

  interest_config:
    enabled: true
    accrual_method: daily_balance
    day_count: actual_365
    capitalization_frequency: daily

    rate_structure:
      type: tiered
      tiers:
        - tier_id: 1
          min_balance: 0
          max_balance: 2499.99
          rate: 0.0000  # No interest below minimum
        - tier_id: 2
          min_balance: 2500.00
          max_balance: 9999.99
          rate: 0.0065  # 0.65% APY
        - tier_id: 3
          min_balance: 10000.00
          max_balance: 99999.99
          rate: 0.0100  # 1.00% APY
        - tier_id: 4
          min_balance: 100000.00
          max_balance: 249999.99
          rate: 0.0120  # 1.20% APY
        - tier_id: 5
          min_balance: 250000.00
          max_balance: null
          rate: 0.0150  # 1.50% APY

    tiering_method: whole_balance

  transaction_limits:
    checks_per_month: 3
    electronic_transfers_per_month: 6
    excess_transaction_fee: 15.00

  minimum_balance:
    to_open: 2500.00
    to_earn_interest: 2500.00
    to_avoid_fee: 2500.00

  features:
    check_writing: true
    debit_card: true
    atm_access: true

  fees:
    - id: "fee_below_minimum"
      name: "Below Minimum Balance Fee"
      amount: 12.00
      frequency: monthly
      condition: "daily_balance < 2500.00 any day in month"
```

### Position Types for Deposits

Deposit account position types can be categorized by their accounting treatment and behavior:

```yaml
position_type_taxonomy:
  primary_positions:
    - id: PRINCIPAL
      description: "Core deposited amount"
      balance_direction: credit
      affects_available: true

  interest_positions:
    - id: ACCRUED_INTEREST
      description: "Interest calculated but not yet paid"
      balance_direction: credit
      affects_available: false  # Until capitalized
      is_memo_position: true

    - id: INTEREST_PAYABLE
      description: "Interest due to be paid to customer"
      balance_direction: credit
      affects_available: true

  pending_positions:
    - id: PENDING_CREDIT
      description: "Incoming deposits awaiting settlement"
      balance_direction: credit
      affects_available: false
      hold_period: product_defined

    - id: PENDING_DEBIT
      description: "Outgoing transactions awaiting settlement"
      balance_direction: credit  # Reduces available
      affects_available: true

  hold_positions:
    - id: ADMINISTRATIVE_HOLD
      description: "Holds placed by bank for various reasons"
      balance_direction: credit
      affects_available: true

    - id: LEGAL_HOLD
      description: "Holds placed due to legal orders"
      balance_direction: credit
      affects_available: true

  maturity_positions:  # Term deposits only
    - id: MATURED_PRINCIPAL
      description: "Principal amount at maturity"
      balance_direction: credit

    - id: MATURED_INTEREST
      description: "Total interest at maturity"
      balance_direction: credit

  overdraft_positions:  # Chequing with overdraft only
    - id: OVERDRAFT_PRINCIPAL
      description: "Borrowed amount via overdraft"
      balance_direction: debit  # Asset to bank

    - id: OVERDRAFT_INTEREST
      description: "Interest owed on overdraft"
      balance_direction: debit
```

### Interest Calculation Patterns

#### Day Count Conventions

Day count conventions determine how interest is calculated over time:

```yaml
day_count_conventions:
  ACTUAL_365:
    name: "Actual/365 (Fixed)"
    description: "Actual days in period divided by 365"
    formula: "actual_days / 365"
    leap_year_handling: ignore  # Always use 365
    common_use: "UK government bonds, some consumer loans"

  ACTUAL_360:
    name: "Actual/360"
    description: "Actual days in period divided by 360"
    formula: "actual_days / 360"
    note: "Results in higher effective rate (365/360 = 1.0139x)"
    common_use: "US money markets, LIBOR-based loans"

  ACTUAL_ACTUAL:
    name: "Actual/Actual"
    description: "Actual days divided by actual days in year"
    formula: "actual_days / (365 or 366)"
    leap_year_handling: include
    common_use: "US Treasury bonds"

  THIRTY_360:
    name: "30/360"
    description: "Assumes 30-day months and 360-day years"
    formula: "(30 * months + days) / 360"
    common_use: "US corporate bonds, mortgages"
    variants:
      - THIRTY_360_US
      - THIRTY_360_EUROPEAN
      - THIRTY_360_ISDA
```

#### Accrual Methods

```yaml
accrual_methods:
  DAILY_BALANCE:
    name: "Daily Balance Method"
    description: "Interest calculated on each day's closing balance"
    formula: "sum(daily_rate * daily_balance)"
    granularity: daily
    common_use: "Most savings accounts, credit cards"

  AVERAGE_DAILY_BALANCE:
    name: "Average Daily Balance"
    description: "Interest on average balance over period"
    formula: "rate * average(daily_balances) * period_fraction"
    calculation_period: monthly  # or statement_cycle
    common_use: "Some savings accounts, money markets"

  MINIMUM_BALANCE:
    name: "Minimum Balance Method"
    description: "Interest on lowest balance in period"
    formula: "rate * min(daily_balances) * period_fraction"
    common_use: "Legacy savings accounts"
    disadvantage: "Single large withdrawal eliminates interest"

  COLLECTED_BALANCE:
    name: "Collected Balance Method"
    description: "Interest on balance excluding uncollected funds"
    formula: "rate * (balance - uncollected_deposits) * days"
    common_use: "Commercial accounts"
```

#### Capitalization Frequencies

```yaml
capitalization_config:
  frequencies:
    - id: DAILY
      period_days: 1
      use_case: "High-frequency compounding, rare for deposits"

    - id: MONTHLY
      period_days: 30  # Approximate
      schedule: "last_business_day"  # or specific_date
      use_case: "Most common for savings accounts"

    - id: QUARTERLY
      period_months: 3
      schedule: "end_of_quarter"
      use_case: "Some CDs and savings accounts"

    - id: SEMI_ANNUALLY
      period_months: 6
      schedule: "june_30_december_31"
      use_case: "Some longer-term CDs"

    - id: ANNUALLY
      period_months: 12
      schedule: "year_end"  # or anniversary_date
      use_case: "Some term deposits, tax-advantaged accounts"

    - id: AT_MATURITY
      period: term_length
      use_case: "Simple interest term deposits"
      note: "No compounding during term"
```

#### Tiered Interest Rates

Two methods for applying tiered rates:

```yaml
tiered_rate_methods:
  WHOLE_BALANCE:
    description: "Entire balance earns rate of highest tier reached"
    example:
      tiers:
        - max: 10000
          rate: 0.02
        - max: 50000
          rate: 0.03
        - max: null
          rate: 0.04
      balance: 75000
      calculation: "75000 * 0.04 = $3000 annual interest"
    advantage: "Simple to calculate and explain"
    disadvantage: "Creates cliff effects at tier boundaries"

  SPLIT_BALANCE:
    description: "Each tier portion earns its respective rate"
    example:
      tiers:
        - max: 10000
          rate: 0.02
        - max: 50000
          rate: 0.03
        - max: null
          rate: 0.04
      balance: 75000
      calculation: |
        Tier 1: 10000 * 0.02 = $200
        Tier 2: 40000 * 0.03 = $1200
        Tier 3: 25000 * 0.04 = $1000
        Total: $2400 annual interest
    advantage: "No cliff effects, smoother progression"
    disadvantage: "More complex to calculate and explain"

  BLENDED_RATE:
    description: "Single effective rate calculated from split balance"
    calculation: "total_interest / total_balance"
    example:
      # From split_balance example above
      blended_rate: "2400 / 75000 = 0.032 (3.2%)"
```

### Account Lifecycle

#### State Machine Definition

```yaml
account_lifecycle:
  states:
    PENDING_APPROVAL:
      description: "Account created but not yet approved"
      allowed_operations: []
      next_states:
        - APPROVED
        - REJECTED
        - WITHDRAWN

    APPROVED:
      description: "Account approved but not yet funded"
      allowed_operations:
        - INITIAL_DEPOSIT
      next_states:
        - ACTIVE
        - EXPIRED  # If not funded within window

    ACTIVE:
      description: "Account fully operational"
      allowed_operations:
        - DEPOSIT
        - WITHDRAWAL
        - TRANSFER
        - INQUIRY
      next_states:
        - DORMANT
        - BLOCKED
        - CLOSED
        - MATURED  # Term deposits only

    DORMANT:
      description: "No activity for extended period"
      trigger:
        no_customer_activity_days: 365  # Configurable
      effects:
        - SUSPEND_INTEREST_ACCRUAL  # Jurisdiction-specific
        - SEND_DORMANCY_NOTIFICATION
      allowed_operations:
        - DEPOSIT  # Reactivates account
        - INQUIRY
      next_states:
        - ACTIVE  # On any customer transaction
        - ESCHEAT  # After statutory period
        - CLOSED

    BLOCKED:
      description: "Temporarily suspended (fraud, legal hold)"
      reasons:
        - SUSPECTED_FRAUD
        - LEGAL_ORDER
        - CUSTOMER_REQUEST
        - REGULATORY_HOLD
      allowed_operations:
        - INQUIRY
        - CREDIT_ONLY  # For some block types
      next_states:
        - ACTIVE
        - CLOSED

    MATURED:  # Term deposits only
      description: "Term deposit reached maturity date"
      trigger:
        date: maturity_date
      effects:
        - CAPITALIZE_FINAL_INTEREST
        - SEND_MATURITY_NOTIFICATION
        - START_GRACE_PERIOD
      allowed_operations:
        - INQUIRY
        - MATURITY_INSTRUCTION
      next_states:
        - ROLLED_OVER  # If reinvestment selected
        - CLOSED
        - ACTIVE  # If transferred to demand account

    ROLLED_OVER:
      description: "Term deposit renewed for new term"
      effects:
        - CREATE_NEW_TERM
        - RESET_MATURITY_DATE
      next_states:
        - ACTIVE  # Immediately transitions

    ESCHEAT:
      description: "Unclaimed property turned over to state"
      trigger:
        dormancy_period: 1825  # ~5 years, varies by state
      effects:
        - TRANSFER_TO_STATE
        - CLOSE_ACCOUNT
      allowed_operations: []
      next_states:
        - CLOSED

    CLOSED:
      description: "Account permanently closed"
      terminal: true
      allowed_operations:
        - INQUIRY  # Historical only
      retention_period: 2555  # ~7 years for records
```

#### Opening

```yaml
account_opening:
  required_information:
    customer:
      - customer_id
      - tax_identification_number
      - date_of_birth  # For individuals
      - address
      - contact_information
    product:
      - product_type_id
      - product_version  # Optional, defaults to current
    preferences:
      - statement_frequency
      - statement_delivery_method
      - interest_payment_preference  # For term deposits
      - maturity_instruction  # For term deposits

  validations:
    - customer_kyc_status: verified
    - customer_age: ">= minimum_age"
    - product_eligibility: check_customer_segment
    - duplicate_check: no_existing_same_product

  initialization:
    position_setup:
      - position: PRINCIPAL
        initial_balance: 0.00
      - position: ACCRUED_INTEREST
        initial_balance: 0.00
    status: PENDING_APPROVAL

  events_emitted:
    - AccountOpeningRequested
    - AccountApproved  # or AccountRejected
    - AccountActivated  # After initial deposit
```

#### Active Operations

```yaml
active_operations:
  deposit:
    channels:
      - branch
      - atm
      - mobile_check_deposit
      - ach_credit
      - wire_transfer
      - internal_transfer
    posting:
      immediate:
        - CREDIT current_balance
      pending:
        - CREDIT pending_deposits
        - schedule: clear after hold_period

  withdrawal:
    channels:
      - branch
      - atm
      - ach_debit
      - wire_transfer
      - check
      - debit_card
    validations:
      - available_balance >= amount
      - within_daily_limit
      - not_on_hold
    posting:
      - DEBIT current_balance
      - IF overdraft: CREDIT overdraft_balance

  interest_accrual:
    schedule: end_of_day
    calculation:
      rate: product.interest_rate
      method: product.accrual_method
      day_count: product.day_count_convention
    posting:
      - CREDIT accrued_interest (memo)

  interest_capitalization:
    schedule: product.capitalization_frequency
    posting:
      - DEBIT accrued_interest
      - CREDIT current_balance
```

#### Dormancy

```yaml
dormancy_handling:
  detection:
    check_schedule: daily
    inactivity_threshold: 365  # days
    activity_types_that_reset:
      - customer_initiated_deposit
      - customer_initiated_withdrawal
      - customer_initiated_transfer
    activity_types_that_do_not_reset:
      - interest_posting
      - fee_charging
      - statement_generation

  notification:
    pre_dormancy_notice:
      days_before: 30
      channels:
        - email
        - mail
    dormancy_notice:
      immediately_on_transition: true

  effects:
    interest_handling:
      option_1: continue_accruing
      option_2: suspend_accrual
      option_3: reduce_rate
      jurisdiction_specific: true
    fee_handling:
      dormancy_fee:
        amount: 5.00
        frequency: monthly
        maximum_deduction: balance  # Cannot create overdraft

  reactivation:
    automatic_on:
      - customer_deposit
      - customer_withdrawal
      - customer_inquiry  # Some banks
    effects:
      - resume_normal_interest_rate
      - recalculate_interest_for_dormancy_period  # Optional
```

#### Maturity (for Term Deposits)

```yaml
maturity_processing:
  pre_maturity:
    notification_schedule:
      - days_before: 30
        notification_type: reminder
      - days_before: 14
        notification_type: action_required
      - days_before: 7
        notification_type: final_notice
    content:
      - current_balance
      - accrued_interest
      - total_at_maturity
      - available_options
      - default_option
      - deadline_for_instructions

  on_maturity_date:
    steps:
      1: calculate_final_interest
      2: capitalize_interest
      3: transition_to_matured_state
      4: await_grace_period_or_instruction

  grace_period:
    duration: 10  # calendar days
    interest_rate: reduced_rate  # or zero
    customer_options:
      - provide_new_instructions
      - make_partial_withdrawal
      - make_additional_deposit  # If product allows

  maturity_execution:
    based_on: customer_instruction or default
    options:
      REINVEST_ALL:
        - create_new_term_deposit
        - principal: matured_principal + matured_interest
        - rate: current_market_rate
        - term: same_or_selected

      REINVEST_PRINCIPAL:
        - create_new_term_deposit
        - principal: matured_principal
        - transfer interest_amount to linked_account

      TRANSFER_TO_SAVINGS:
        - transfer total_balance to linked_savings
        - close term_deposit

      WITHDRAW:
        - issue check or transfer to external
        - close term_deposit
```

#### Closure

```yaml
account_closure:
  triggers:
    - customer_request
    - bank_initiated  # Due to terms violation
    - dormancy_escheatment
    - death_of_account_holder
    - maturity_with_withdrawal_instruction

  prerequisites:
    - resolve_pending_transactions
    - release_all_holds
    - calculate_final_interest
    - assess_any_closure_fees

  process:
    1: block_new_transactions
    2: settle_pending_items
    3: calculate_final_balances
    4: apply_early_termination_penalty  # If applicable
    5: disburse_remaining_funds
    6: generate_final_statement
    7: set_status_closed
    8: begin_retention_period

  disbursement_methods:
    - transfer_to_linked_account
    - official_check_mailed
    - wire_transfer
    - branch_pickup

  record_retention:
    period: 7  # years
    data_retained:
      - account_information
      - transaction_history
      - statements
      - correspondence
```

### Posting Rules for Deposits

```yaml
posting_rules:
  # Transaction-triggered rules

  - id: "rule_deposit_cash"
    name: "Cash Deposit"
    trigger:
      event: DEPOSIT_RECEIVED
      conditions:
        - deposit_type: CASH
    entries:
      - debit:
          position: BANK_CASH_ON_HAND
          amount: transaction.amount
        credit:
          position: CUSTOMER_CURRENT_BALANCE
          amount: transaction.amount
    immediate_availability: true

  - id: "rule_deposit_check"
    name: "Check Deposit"
    trigger:
      event: DEPOSIT_RECEIVED
      conditions:
        - deposit_type: CHECK
    entries:
      - debit:
          position: UNCOLLECTED_FUNDS
          amount: transaction.amount
        credit:
          position: CUSTOMER_PENDING_DEPOSITS
          amount: transaction.amount
    hold_period:
      default: 2  # business days
      large_check: 5  # for checks > threshold
      new_account: 7  # first 30 days

  - id: "rule_check_cleared"
    name: "Check Cleared"
    trigger:
      event: CHECK_CLEARED
    entries:
      - debit:
          position: CUSTOMER_PENDING_DEPOSITS
          amount: transaction.amount
        credit:
          position: CUSTOMER_CURRENT_BALANCE
          amount: transaction.amount
      - debit:
          position: CORRESPONDENT_BANK_ACCOUNT
          amount: transaction.amount
        credit:
          position: UNCOLLECTED_FUNDS
          amount: transaction.amount

  - id: "rule_withdrawal"
    name: "Withdrawal"
    trigger:
      event: WITHDRAWAL_REQUESTED
    validations:
      - available_balance >= amount
      - within_daily_limit
    entries:
      - debit:
          position: CUSTOMER_CURRENT_BALANCE
          amount: transaction.amount
        credit:
          position: BANK_CASH_ON_HAND
          amount: transaction.amount

  - id: "rule_overdraft_usage"
    name: "Overdraft Usage"
    trigger:
      event: WITHDRAWAL_REQUESTED
      conditions:
        - current_balance < amount
        - overdraft_enabled: true
        - overdraft_available >= shortfall
    entries:
      - debit:
          position: CUSTOMER_CURRENT_BALANCE
          amount: current_balance
        credit:
          position: BANK_CASH
          amount: transaction.amount
      - debit:
          position: CUSTOMER_OVERDRAFT_BALANCE
          amount: shortfall
        credit:
          position: OVERDRAFT_LIABILITY
          amount: shortfall

  # Scheduled rules

  - id: "rule_interest_accrual"
    name: "Daily Interest Accrual"
    trigger:
      event: END_OF_DAY
      schedule: daily
    calculation:
      rate: product.interest_rate
      balance: position.CURRENT_BALANCE
      day_count: product.day_count_convention
    entries:
      - debit:
          position: INTEREST_EXPENSE  # P&L
          amount: calculated_interest
        credit:
          position: CUSTOMER_ACCRUED_INTEREST
          amount: calculated_interest

  - id: "rule_interest_capitalization"
    name: "Monthly Interest Capitalization"
    trigger:
      event: END_OF_MONTH
      schedule: product.capitalization_frequency
    entries:
      - debit:
          position: CUSTOMER_ACCRUED_INTEREST
          amount: accrued_amount
        credit:
          position: CUSTOMER_CURRENT_BALANCE
          amount: accrued_amount

  - id: "rule_monthly_fee"
    name: "Monthly Maintenance Fee"
    trigger:
      event: START_OF_MONTH
      schedule: monthly
    conditions:
      - fee_waiver_conditions not met
    entries:
      - debit:
          position: CUSTOMER_CURRENT_BALANCE
          amount: product.monthly_fee
        credit:
          position: FEE_INCOME  # P&L
          amount: product.monthly_fee
```

### Regulatory Considerations (Reference)

This section provides reference information on regulatory requirements that affect deposit product modeling. Implementation details are jurisdiction-specific.

#### Deposit Insurance

| Jurisdiction | Authority | Standard Coverage |
|--------------|-----------|-------------------|
| United States | FDIC | $250,000 per depositor, per institution, per ownership category |
| Canada | CDIC | CAD $100,000 per eligible deposit category |
| European Union | Deposit Guarantee Schemes | EUR 100,000 per depositor, per bank |
| United Kingdom | FSCS | GBP 85,000 per eligible depositor |

**Modeling Implications**:
- Track ownership categories for coverage calculation
- Support beneficial ownership disclosure
- Enable coverage limit reporting

#### Interest Disclosure Requirements (US - Regulation DD/Truth in Savings)

- Annual Percentage Yield (APY) must be disclosed
- APY calculation: `APY = (1 + periodic_rate)^periods_per_year - 1`
- Interest rate vs APY distinction required
- Fee disclosure requirements
- Periodic statement requirements

#### Transaction Reporting (US - Regulation E)

- Electronic fund transfer disclosures
- Error resolution procedures
- Periodic statement requirements for electronic transactions

#### Anti-Money Laundering (AML/KYC)

- Customer due diligence at account opening
- Transaction monitoring thresholds
- Currency Transaction Reports (CTRs) for cash > $10,000
- Suspicious Activity Reports (SARs)

**Modeling Implications**:
- Capture required customer identification data
- Support transaction flagging and holds
- Enable regulatory reporting exports

## Domain Model Elements

### Aggregates

```yaml
aggregates:
  DepositAccount:
    root_entity: DepositAccount
    entities:
      - Position
      - ScheduledTransaction
      - Hold
    value_objects:
      - Balance
      - InterestRate
      - AccountNumber
    invariants:
      - "available_balance >= 0 unless overdraft_enabled"
      - "sum(position_balances) must reconcile"
      - "term_deposit: principal locked until maturity"

  DepositProductType:
    root_entity: DepositProductType
    entities:
      - PositionTypeDefinition
      - InterestTier
      - FeeDefinition
      - TransactionLimit
    value_objects:
      - TermConfiguration
      - DayCountConvention
      - CapitalizationSchedule
    invariants:
      - "interest_tiers must be contiguous"
      - "version immutable once published"
```

### Entities

```yaml
entities:
  DepositAccount:
    identity: account_id
    attributes:
      - account_number: AccountNumber
      - product_type_ref: ProductTypeId
      - customer_ref: CustomerId
      - status: AccountStatus
      - opened_date: Date
      - closed_date: Date?
      - maturity_date: Date?  # Term deposits
      - last_activity_date: Date
      - positions: List<Position>

  Position:
    identity: position_id
    parent: DepositAccount
    attributes:
      - position_type: PositionType
      - balance: Money
      - as_of_date: DateTime
      - is_memo: Boolean

  DepositProductType:
    identity: product_type_id
    attributes:
      - code: String
      - name: String
      - category: DepositCategory
      - version: SemanticVersion
      - effective_date: Date
      - status: ProductStatus
      - position_types: List<PositionTypeDefinition>
      - interest_config: InterestConfiguration
      - fee_config: List<FeeDefinition>
```

### Value Objects

```yaml
value_objects:
  Money:
    properties:
      amount: Decimal(precision=19, scale=4)
      currency: CurrencyCode
    validation:
      - amount must have <= 4 decimal places

  AccountNumber:
    properties:
      value: String
    validation:
      - format matches institution pattern
      - check digit valid

  InterestRate:
    properties:
      value: Decimal
      type: RateType  # FIXED, VARIABLE, TIERED
      effective_date: Date

  DayCountConvention:
    enum:
      - ACTUAL_365
      - ACTUAL_360
      - ACTUAL_ACTUAL
      - THIRTY_360

  AccountStatus:
    enum:
      - PENDING_APPROVAL
      - APPROVED
      - ACTIVE
      - DORMANT
      - BLOCKED
      - MATURED
      - CLOSED

  DepositCategory:
    enum:
      - DEMAND_DEPOSIT
      - SAVINGS
      - MONEY_MARKET
      - TERM_DEPOSIT
```

### Domain Services

```yaml
domain_services:
  InterestCalculator:
    operations:
      - calculateDailyAccrual(account, date): Money
      - calculateCapitalization(account, period): Money
      - applyTieredRate(balance, tiers): Rate
      - projectInterest(account, future_date): Money

  DepositAccountLifecycleService:
    operations:
      - transitionTo(account, newStatus): Result
      - checkDormancy(account): Boolean
      - processMaturity(account): MaturityResult
      - executeRollover(account, instruction): NewTermDeposit

  BalanceCalculator:
    operations:
      - calculateAvailable(account): Money
      - calculateCollected(account): Money
      - projectBalance(account, date): Money
```

## Patterns Identified

### 1. Knowledge-Level Product Configuration

Separate product definition (knowledge level) from account instances (operational level). Products define position types, interest rules, and fee structures; accounts instantiate these with actual data.

### 2. Position-Based Balance Tracking

Use multiple position types within an account to track different balance categories. This enables proper accounting treatment and complex calculations like tiered interest.

### 3. Event-Driven Posting Rules

Express business rules as posting rules triggered by events. This enables configuration-driven behavior changes without code modifications.

### 4. State Machine Lifecycle Management

Model account lifecycle as a state machine with explicit transitions, guards, and effects. This ensures consistent behavior and enables clear audit trails.

### 5. Scheduled Processing Pattern

Separate immediate transaction processing from scheduled batch operations (interest accrual, capitalization, fee assessment). This pattern supports both real-time and end-of-day processing.

### 6. Tiered Rate Calculation

Support both whole-balance and split-balance tiering methods, configurable per product. Encapsulate tier logic in a dedicated calculator service.

### 7. Term Deposit Maturity Pattern

Model maturity as a state transition with configurable pre-notification, grace period, and execution options. Support automatic rollover with customizable parameters.

## Sample YAML Configurations

See individual product type sections above for complete sample configurations:
- Basic Chequing Account
- High-Yield Savings Account
- 12-Month Certificate of Deposit
- Premium Money Market Account

## Integration Points

### To Other Research Topics

| Topic | Integration Point |
|-------|-------------------|
| [01-analysis-patterns.md](01-analysis-patterns.md) | Account, Transaction, Entry, PostingRule patterns directly apply |
| [02-reference-implementations.md](02-reference-implementations.md) | Position type modeling from transaction-accounts |
| [03-bian-framework.md](03-bian-framework.md) | Savings Account Facility, Current Account Facility service domains |
| [04-iso20022-messaging.md](04-iso20022-messaging.md) | CAMT messages for statement generation |
| [07-liquidity-management.md](07-liquidity-management.md) | Deposit accounts as sources/targets for sweeps |
| [08-fees-billing-pricing.md](08-fees-billing-pricing.md) | Fee configuration and assessment patterns |

### External Systems

- **General Ledger**: Posting entries for interest expense, fee income
- **Payment Systems**: ACH, wire, card networks for transactions
- **Regulatory Reporting**: FDIC call reports, interest rate reporting
- **Customer Communication**: Notifications, statements
- **Tax Reporting**: 1099-INT generation

## Sources and References

1. [Deposit Account Life Cycle and States - Mambu](https://support.mambu.com/docs/deposit-accounts-life-cycle-and-states) - Comprehensive deposit lifecycle documentation
2. [Day Count Convention - Wikipedia](https://en.wikipedia.org/wiki/Day_count_convention) - Interest calculation standards
3. [30/360 vs Actual/360 vs Actual/365 - PropertyMetrics](https://propertymetrics.com/blog/30-360-vs-actual-360-vs-actual-365/) - Day count comparison
4. [Apache Fineract Deposit Module](https://cwiki.apache.org/confluence/display/FINERACT/Deposit) - Open source deposit implementation
5. [Apache Fineract: Savings and Deposit Management](https://finecko.com/docs/fineract/features/savings-deposit.html) - Fineract feature documentation
6. [Thought Machine Vault Core](https://www.thoughtmachine.net/vault-core) - Modern core banking smart contracts
7. [CD Rollover and Renewal - CFPB](https://www.consumerfinance.gov/ask-cfpb/what-is-a-certificate-of-deposit-cd-rollover-or-renewal-en-923/) - Regulatory guidance on term deposits
8. [FDIC Deposit Insurance FAQs](https://www.fdic.gov/resources/deposit-insurance/faq) - Insurance coverage rules
9. [Non-Maturity Deposit Modeling - Zanders](https://zandersgroup.com/en/insights/blog/savings-modelling-series-non-maturing-deposits-model-concepts/) - NMD modeling concepts
10. [Account Events Lifecycle Guide - Temenos](https://developer.temenos.com/article/account-events-lifecycle-guide) - Event-driven account processing

## Open Questions

1. **Multi-currency Deposits**: How should position types handle deposits in multiple currencies within a single account? Should each currency have separate positions or use conversion to base currency?

2. **Negative Interest Rates**: How should the model handle negative interest rate scenarios where customers pay interest on deposits?

3. **Islamic Banking Products**: How do Mudarabah (profit-sharing) and Wadiah (safekeeping) accounts differ in position type and interest calculation modeling?

4. **Real-time vs Batch Interest**: Should interest accrual be real-time (on each transaction) or batch (end-of-day)? What are the trade-offs?

5. **Cross-border Deposits**: How do deposit products need to change to support multi-jurisdiction regulatory requirements (e.g., EU deposit guarantee schemes)?

6. **Dormancy Variations**: How do we model the significant variations in dormancy rules across different US states and international jurisdictions?

7. **Joint Account Ownership**: How should position types and lifecycle management handle joint accounts with different ownership percentages?

8. **Linked Account Structures**: How do product bundles (e.g., chequing + savings with automatic sweep) affect the domain model?
