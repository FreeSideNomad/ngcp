# Investment Portfolio Domain

## Summary

Investment portfolio accounting represents a specialized domain that differs significantly from traditional banking positions. While banking positions track cash balances and liability/asset relationships with interest accrual, investment portfolios track ownership stakes in securities with complex valuation, corporate action processing, and performance measurement requirements. The domain encompasses position management (including lot accounting with multiple cost basis methods), corporate action handling (dividends, splits, mergers), mark-to-market valuation, NAV calculation, and sophisticated performance attribution analysis.

This research explores the key patterns and structures needed to model investment portfolios within a configuration-driven platform. The domain requires support for multiple instrument types (equities, fixed income, derivatives, mutual funds/ETFs), various position accounting methods (FIFO, LIFO, average cost), real-time and end-of-day valuation, and comprehensive reporting for both regulatory compliance and performance analysis. The FIX protocol provides industry-standard messaging for trading integration, while accounting standards (GAAP/IFRS) dictate how unrealized gains/losses flow through financial statements.

The investment portfolio domain presents unique challenges including handling corporate actions that modify position quantities and cost bases, managing both long and short positions with associated borrowing mechanics, calculating time-weighted and money-weighted returns, and meeting diverse regulatory reporting requirements (SEC Forms 13F, N-PX, Form ADV).

## Research Questions Addressed

### 1. How are investment positions different from banking positions?

**Finding**: Investment positions differ from banking positions in several fundamental ways:

| Aspect | Banking Position | Investment Position |
|--------|------------------|---------------------|
| **Nature** | Cash balance representing liability/asset | Ownership stake in securities |
| **Valuation** | Book value (nominal) | Fair value (mark-to-market) |
| **Tracking Unit** | Currency amount | Shares/units with cost basis |
| **Lot Concept** | Not applicable | Tax lots with individual cost bases |
| **Direction** | Typically unidirectional | Long and short positions |
| **Income** | Interest accrual | Dividends, coupon payments, capital gains |
| **Corporate Events** | Rate changes | Splits, dividends, mergers, rights issues |
| **Pricing** | Face value | Market price fluctuation |

Investment positions require tracking of both quantity (number of shares/units) and multiple valuations simultaneously: original cost basis (for tax purposes), current market value (for NAV), and potentially amortized cost (for fixed income held to maturity).

### 2. What corporate actions affect portfolio accounting?

**Finding**: Corporate actions are company-initiated events that affect shareholders' positions. They fall into two categories:

**Mandatory Corporate Actions** (automatic, no shareholder choice):
- Cash dividends
- Stock dividends
- Stock splits and reverse splits
- Mergers and acquisitions (cash or stock consideration)
- Spin-offs
- Name/symbol changes
- Delisting

**Voluntary Corporate Actions** (require shareholder election):
- Tender offers
- Exchange offers
- Rights issues
- Conversion options
- Odd-lot offers

Each action type requires specific processing logic to adjust position quantities, cost bases, and record income/expenses appropriately.

### 3. How is portfolio valuation and NAV calculated?

**Finding**: NAV (Net Asset Value) calculation follows this formula:

```
NAV = (Total Assets - Total Liabilities) / Outstanding Shares
```

**Assets include:**
- Securities at current market prices
- Cash and cash equivalents
- Receivables (dividends, interest)
- Accrued income

**Liabilities include:**
- Payables
- Accrued expenses
- Management fees
- Borrowed securities (for short positions)

NAV is typically calculated daily for mutual funds and ETFs (required by SEC after NYSE close at 4pm ET). Mark-to-market valuation requires obtaining current prices from pricing services, exchanges, or brokers, and handling special cases like illiquid securities, foreign securities in different time zones, and securities without readily available market prices.

### 4. What reporting requirements exist?

**Finding**: Key regulatory reporting requirements include:

| Report | Requirement | Frequency | Threshold |
|--------|------------|-----------|-----------|
| **Form 13F** | Holdings of Section 13(f) securities | Quarterly | $100M AUM |
| **Form N-PX** | Proxy voting records | Annual | Form 13F filers |
| **Form ADV** | Investment adviser registration | Annual (with amendments) | Registered advisers |
| **Form N-PORT** | Portfolio holdings | Monthly | Registered funds |
| **Custody Rule** | Audited financials | 120 days post FYE | Private funds |

Additional reporting includes client statements, performance reports, tax documents (1099s), and regulatory filings for specific security types.

## Key Findings

### Portfolio Accounting Overview

Portfolio accounting (also known as investment accounting or securities accounting) is a specialized discipline that tracks investment holdings, valuations, and performance. Leading systems in this space include:

- **SS&C Geneva**: Industry standard for hedge funds with robust multi-currency support, "knowledge date" feature for historical state reconstruction
- **BNY Accounting Solutions**: Supports regulatory accounting (GAAP, IFRS, tax) with real-time portfolio views
- **Allvue Systems**: Credit and equity portfolio management with integrated fund accounting
- **CWAN**: Front-to-back platform with AI capabilities and single security master

Key architectural patterns in these systems include:
- **Security Master**: Central repository of instrument definitions
- **Position Keeper**: Real-time position tracking with lot-level detail
- **Corporate Actions Processor**: Handles position adjustments from events
- **Valuation Engine**: Mark-to-market pricing and NAV calculation
- **Performance Calculator**: Return calculations and attribution

### Position Management

#### Lot Accounting

Tax lots are groups of securities acquired in a single transaction sharing the same cost basis. Each lot tracks:

```yaml
tax_lot:
  lot_id: "LOT-001"
  security_id: "AAPL"
  acquisition_date: "2024-01-15"
  quantity: 100
  cost_per_share: 185.50
  total_cost: 18550.00
  cost_basis_method: "FIFO"
  holding_period: "long_term"  # > 1 year
  adjustments:
    - type: "stock_split"
      date: "2024-06-01"
      ratio: "4:1"
      pre_quantity: 100
      post_quantity: 400
      adjusted_cost_per_share: 46.375
```

#### Cost Basis Methods (FIFO, LIFO, Average)

Different cost basis methods produce different tax outcomes:

**FIFO (First In, First Out)**
- Default method for most brokers
- Sells earliest acquired shares first
- Advantages: Longer holding periods, more likely long-term capital gains rates
- Best for: Long-term investors in rising markets

**LIFO (Last In, First Out)**
- Sells most recently acquired shares first
- Advantages: Higher cost basis in rising market = lower gains
- Disadvantages: More likely short-term capital gains

**Average Cost**
- Divides total cost by total shares
- Available for mutual funds, ETFs, ETNs
- Advantages: Simple tracking, smooths out purchase price variations
- Shares depleted on FIFO basis

**Specific Identification**
- Investor selects which lots to sell
- Maximum tax optimization flexibility
- Requires detailed record keeping

**HIFO (Highest In, First Out)**
- Prioritizes highest cost basis lots
- Minimizes capital gains

**Tax Lot Optimizer**
- Algorithm considers holding period and cost basis
- Balances short-term vs long-term gains

```yaml
cost_basis_configuration:
  default_method: "FIFO"
  allowed_methods:
    - "FIFO"
    - "LIFO"
    - "AVERAGE_COST"
    - "SPECIFIC_ID"
    - "HIFO"
    - "TAX_OPTIMIZED"
  average_cost_eligible:
    - "MUTUAL_FUND"
    - "ETF"
    - "ETN"
  wash_sale_tracking: true
  wash_sale_window_days: 30
```

#### Long/Short Positions

**Long Positions**
- Standard ownership: buy security expecting price appreciation
- Risk limited to investment amount
- Entitled to dividends and voting rights

**Short Positions**
- Borrow securities from lender (typically custodian/broker)
- Sell borrowed securities
- Obligation to return securities
- Theoretically unlimited risk
- Must pay dividends to lender
- Subject to margin requirements
- Securities may be "called back"

```yaml
short_position:
  position_id: "SHORT-001"
  security_id: "XYZ"
  quantity: -500  # Negative indicates short
  borrow_rate: 0.0025  # 25 bps annual
  borrow_start_date: "2024-03-01"
  margin_requirement: 150  # percentage
  collateral_posted: 75000.00
  dividend_obligation: true
  lender: "CUSTODIAN-A"
  recall_risk: "medium"
```

**Net Exposure Calculation**
```
Gross Long = Sum of all long position values
Gross Short = Sum of all short position values (absolute)
Net Exposure = (Gross Long - Gross Short) / Total Capital
Gross Exposure = (Gross Long + Gross Short) / Total Capital
```

### Investment Instruments

#### Equities

Common and preferred stocks representing ownership in corporations:

```yaml
equity_instrument:
  security_type: "EQUITY"
  sub_type: "COMMON_STOCK"
  identifier:
    symbol: "AAPL"
    cusip: "037833100"
    isin: "US0378331005"
    sedol: "2046251"
  exchange: "NASDAQ"
  currency: "USD"
  lot_size: 1
  settlement_days: 2  # T+2
  dividend_eligible: true
  voting_rights: true
  fractional_allowed: true
```

#### Fixed Income

Bonds and other debt instruments with contractual cash flows:

```yaml
fixed_income_instrument:
  security_type: "FIXED_INCOME"
  sub_type: "CORPORATE_BOND"
  identifier:
    cusip: "594918104"
    isin: "US5949181045"
  issuer: "Microsoft Corporation"
  face_value: 1000.00
  coupon_rate: 0.0375  # 3.75%
  coupon_frequency: "SEMI_ANNUAL"
  maturity_date: "2033-08-08"
  day_count_convention: "30/360"
  accrued_interest_calculation: true
  settlement_days: 2
  callable: false
  credit_rating: "AAA"
  price_type: "PERCENTAGE"  # Quoted as % of par
```

**Fixed Income Specific Accounting:**
- Accrued interest tracking
- Premium/discount amortization
- Effective yield calculation
- Duration and convexity

#### Mutual Funds/ETFs

Pooled investment vehicles with NAV-based pricing:

```yaml
fund_instrument:
  security_type: "FUND"
  sub_type: "ETF"  # or "MUTUAL_FUND", "CLOSED_END_FUND"
  identifier:
    symbol: "SPY"
    cusip: "78462F103"
  nav_frequency: "DAILY"
  expense_ratio: 0.0009  # 9 bps
  distribution_frequency: "QUARTERLY"
  minimum_investment: 0
  redemption_fee: null
  # ETF specific
  creation_unit_size: 50000
  premium_discount_tracking: true
  intraday_nav_estimate: true
```

**Key Differences:**

| Aspect | Mutual Fund | ETF |
|--------|-------------|-----|
| Trading | End of day NAV | Intraday market price |
| Pricing | NAV only | Market price (may differ from NAV) |
| Minimum | Often $1000+ | 1 share |
| Cost Basis | Average cost allowed | All methods |
| Creation | Direct with fund | Authorized participants |

#### Derivatives

Instruments deriving value from underlying assets:

```yaml
derivative_instrument:
  security_type: "DERIVATIVE"
  sub_type: "OPTION"
  option_type: "CALL"  # or "PUT"
  underlying:
    security_id: "AAPL"
    security_type: "EQUITY"
  strike_price: 200.00
  expiration_date: "2024-12-20"
  style: "AMERICAN"  # or "EUROPEAN"
  contract_size: 100
  settlement_type: "PHYSICAL"  # or "CASH"
  premium_paid: 5.50
  greeks:
    delta: 0.65
    gamma: 0.02
    theta: -0.05
    vega: 0.15

# Futures
futures_instrument:
  security_type: "DERIVATIVE"
  sub_type: "FUTURE"
  underlying: "S&P500_INDEX"
  contract_month: "2024-12"
  contract_size: 50
  tick_size: 0.25
  tick_value: 12.50
  initial_margin: 12500.00
  maintenance_margin: 11000.00
  daily_settlement: true
```

### Corporate Actions

Corporate actions require careful processing to maintain accurate position records:

#### Dividends

```yaml
dividend_action:
  action_type: "CASH_DIVIDEND"
  security_id: "AAPL"
  announcement_date: "2024-01-25"
  ex_dividend_date: "2024-02-09"
  record_date: "2024-02-12"
  payment_date: "2024-02-15"
  amount_per_share: 0.24
  currency: "USD"
  tax_treatment:
    qualified: true
    withholding_rate: 0.00  # For US holders

processing_rules:
  - name: "record_dividend_receivable"
    trigger: "record_date"
    conditions:
      - position_quantity > 0
      - position_held_on: "record_date"
    actions:
      - create_receivable:
          amount: "position_quantity * dividend_amount"
          due_date: "payment_date"

  - name: "settle_dividend"
    trigger: "payment_date"
    actions:
      - credit_cash: "receivable_amount"
      - close_receivable: true
      - record_income:
          category: "DIVIDEND_INCOME"
          qualified: "dividend.qualified"
```

**Stock Dividend:**
- Issues additional shares instead of cash
- Adjusts cost basis across increased shares
- No immediate tax event

#### Stock Splits

```yaml
stock_split_action:
  action_type: "STOCK_SPLIT"
  security_id: "NVDA"
  announcement_date: "2024-05-22"
  effective_date: "2024-06-10"
  split_ratio:
    numerator: 10
    denominator: 1  # 10-for-1 split

processing_rules:
  - name: "process_split"
    trigger: "effective_date"
    actions:
      - adjust_quantity:
          formula: "old_quantity * (numerator / denominator)"
      - adjust_cost_per_share:
          formula: "old_cost * (denominator / numerator)"
      - adjust_lot_records: true
      - no_gain_loss_recognition: true
```

**Reverse Split:**
- Reduces share count
- Increases per-share price
- Often used to meet exchange listing requirements
- May result in fractional shares (typically cashed out)

#### Mergers & Acquisitions

```yaml
merger_action:
  action_type: "MERGER"
  target_security: "TARGET_CO"
  acquirer_security: "ACQUIRER_INC"
  announcement_date: "2024-02-01"
  effective_date: "2024-06-15"
  consideration:
    type: "MIXED"  # CASH, STOCK, or MIXED
    cash_per_share: 25.00
    stock_exchange_ratio: 0.5  # 0.5 acquirer shares per target share

processing_rules:
  - name: "process_merger"
    trigger: "effective_date"
    actions:
      - close_target_position: true
      - receive_cash:
          amount: "target_shares * cash_per_share"
      - receive_stock:
          security: "ACQUIRER_INC"
          quantity: "target_shares * exchange_ratio"
      - calculate_gain_loss:
          proceeds: "cash_received + (new_shares * acquirer_price)"
          cost_basis: "original_target_cost"
      - establish_new_cost_basis:
          method: "carryover_adjusted"
```

#### Rights Issues

```yaml
rights_issue_action:
  action_type: "RIGHTS_ISSUE"
  security_id: "XYZ"
  announcement_date: "2024-03-01"
  ex_rights_date: "2024-03-15"
  subscription_deadline: "2024-04-01"
  subscription_price: 45.00
  rights_ratio: "1:5"  # 1 new share for every 5 held
  rights_tradeable: true

voluntary_processing:
  options:
    - action: "EXERCISE"
      description: "Subscribe to new shares at subscription price"
      result:
        new_shares: "rights_entitled"
        cost: "subscription_price * new_shares"
    - action: "SELL"
      description: "Sell rights in market"
      result:
        cash: "market_price * rights_quantity"
        gain_loss: "sale_proceeds - allocated_cost"
    - action: "LAPSE"
      description: "Let rights expire"
      result:
        cost_basis_adjustment: true  # May allocate basis to lapsed rights
```

### Valuation

#### Mark-to-Market

Daily revaluation of positions to current market prices:

```yaml
valuation_policy:
  name: "daily_mark_to_market"
  frequency: "DAILY"
  valuation_time: "16:00"
  timezone: "America/New_York"

price_hierarchy:
    - source: "PRIMARY_EXCHANGE"
      price_type: "CLOSING_PRICE"
      priority: 1
    - source: "PRICING_SERVICE"
      providers: ["BLOOMBERG", "REFINITIV", "ICE"]
      price_type: "EVALUATED"
      priority: 2
    - source: "BROKER_QUOTE"
      price_type: "MID"
      priority: 3
    - source: "FAIR_VALUE_MODEL"
      price_type: "CALCULATED"
      priority: 4

special_cases:
  illiquid_securities:
    method: "FAIR_VALUE"
    frequency: "MONTHLY"
    requires_committee_approval: true

  foreign_securities:
    adjustment: "FAIR_VALUE_FACTOR"
    reason: "Market movement after local close"

  private_securities:
    method: "LAST_FUNDING_ROUND"
    alternative: "DCF_MODEL"
    review_frequency: "QUARTERLY"
```

#### NAV Calculation

```yaml
nav_calculation:
  name: "daily_nav"
  calculation_time: "18:00"  # After pricing complete

components:
  assets:
    - category: "MARKETABLE_SECURITIES"
      valuation: "MARK_TO_MARKET"
    - category: "CASH"
      valuation: "NOMINAL"
    - category: "RECEIVABLES"
      items:
        - "DIVIDENDS_RECEIVABLE"
        - "INTEREST_RECEIVABLE"
        - "SALE_PROCEEDS_RECEIVABLE"
    - category: "PREPAID_EXPENSES"

  liabilities:
    - category: "PAYABLES"
      items:
        - "PURCHASES_PAYABLE"
        - "MANAGEMENT_FEE_PAYABLE"
        - "REDEMPTIONS_PAYABLE"
    - category: "BORROWED_SECURITIES"
      valuation: "MARK_TO_MARKET"
    - category: "ACCRUED_EXPENSES"

formula: |
  NAV = (Total Assets - Total Liabilities) / Shares Outstanding
  NAV Per Share = NAV / Outstanding Shares
```

#### Unrealized Gains/Losses

```yaml
unrealized_gl_calculation:
  position_id: "POS-001"
  security_id: "AAPL"
  quantity: 100
  cost_basis: 15000.00  # $150/share
  current_market_value: 19500.00  # $195/share

  calculation:
    unrealized_gain: 4500.00  # MVL - Cost
    unrealized_gain_percent: 30.0  # (Gain / Cost) * 100

accounting_treatment:
  classification: "TRADING"  # or "AFS", "HTM"

  trading_securities:
    unrealized_gl_location: "INCOME_STATEMENT"
    affects_net_income: true

  available_for_sale:
    unrealized_gl_location: "OTHER_COMPREHENSIVE_INCOME"
    affects_net_income: false
    affects_equity: true

  held_to_maturity:
    unrealized_gl_location: "NONE"  # Carried at amortized cost
    impairment_testing: true
```

### Performance Measurement

#### Time-Weighted Returns (TWR)

TWR measures portfolio performance independent of cash flows, making it ideal for evaluating investment manager skill:

```yaml
twr_calculation:
  method: "TRUE_TIME_WEIGHTED"
  description: "Geometrically links sub-period returns around cash flows"

algorithm:
  steps:
    - name: "identify_cash_flows"
      description: "Mark each external cash flow (deposits/withdrawals)"

    - name: "calculate_sub_period_returns"
      formula: |
        HPR = (Ending Value - Beginning Value - Cash Flow) /
              (Beginning Value + Cash Flow * Weight Factor)

    - name: "link_sub_periods"
      formula: |
        TWR = [(1 + HPR1) * (1 + HPR2) * ... * (1 + HPRn)] - 1

example:
  period_1:
    beginning_value: 100000
    ending_value: 108000
    cash_flow: 0
    return: 0.08  # 8%

  period_2:
    beginning_value: 108000
    deposit: 50000
    ending_value: 165000
    return: 0.044  # 4.4%

  cumulative_twr: 0.1275  # (1.08 * 1.044) - 1 = 12.75%

use_cases:
  - "Manager performance comparison"
  - "Benchmark comparison"
  - "GIPS compliance"
```

#### Money-Weighted Returns (MWR/IRR)

MWR reflects the actual investor experience including timing of cash flows:

```yaml
mwr_calculation:
  method: "INTERNAL_RATE_OF_RETURN"
  description: "Rate that sets NPV of all cash flows to zero"

formula: |
  0 = CF0 + CF1/(1+r)^t1 + CF2/(1+r)^t2 + ... + CFn/(1+r)^tn

  Where:
  - CF = Cash flow (negative for deposits, positive for withdrawals)
  - r = Money-weighted return (IRR)
  - t = Time in years

example:
  cash_flows:
    - date: "2024-01-01"
      amount: -100000  # Initial investment
    - date: "2024-04-01"
      amount: -50000   # Additional investment
    - date: "2024-12-31"
      amount: 165000   # Ending value (as if withdrawn)

  calculated_irr: 0.095  # 9.5% annualized

use_cases:
  - "Investor personal return"
  - "Private equity/VC fund returns"
  - "Dollar-weighted performance"

comparison_to_twr:
  same_when: "No external cash flows"
  higher_when: "Cash added before good performance"
  lower_when: "Cash added before poor performance"
```

#### Attribution Analysis

Performance attribution breaks down returns into contributing factors:

```yaml
attribution_analysis:
  framework: "BRINSON_FACHLER"

components:
  allocation_effect:
    description: "Return from over/underweighting sectors vs benchmark"
    formula: |
      (Portfolio Weight - Benchmark Weight) *
      (Benchmark Sector Return - Total Benchmark Return)

  selection_effect:
    description: "Return from security selection within sectors"
    formula: |
      Benchmark Weight *
      (Portfolio Sector Return - Benchmark Sector Return)

  interaction_effect:
    description: "Combined effect of allocation and selection"
    formula: |
      (Portfolio Weight - Benchmark Weight) *
      (Portfolio Sector Return - Benchmark Sector Return)

example_output:
  total_portfolio_return: 0.125  # 12.5%
  benchmark_return: 0.10         # 10.0%
  active_return: 0.025           # 2.5%

  attribution:
    allocation_effect: 0.008     # 0.8%
    selection_effect: 0.015      # 1.5%
    interaction_effect: 0.002    # 0.2%
    total_explained: 0.025       # 2.5%

additional_analyses:
  - type: "FACTOR_ATTRIBUTION"
    factors: ["MARKET", "SIZE", "VALUE", "MOMENTUM", "QUALITY"]

  - type: "FIXED_INCOME_ATTRIBUTION"
    factors: ["DURATION", "YIELD_CURVE", "SPREAD", "SELECTION"]

  - type: "CURRENCY_ATTRIBUTION"
    factors: ["LOCAL_RETURN", "CURRENCY_EFFECT", "HEDGING"]
```

### Regulatory Considerations (Reference)

This section provides reference to regulatory requirements without implementing specific compliance solutions:

```yaml
regulatory_framework:
  sec_reporting:
    form_13f:
      description: "Quarterly holdings report for institutional managers"
      threshold: 100000000  # $100M AUM
      frequency: "QUARTERLY"
      deadline_days: 45  # After quarter end
      format: "XML_EDGAR"

    form_n_px:
      description: "Proxy voting record"
      applicable_to: "13F_FILERS"
      frequency: "ANNUAL"

    form_adv:
      description: "Investment adviser registration"
      parts: ["PART_1", "PART_2A", "PART_2B"]
      amendments: "MATERIAL_CHANGES"

  custody_rule:
    rule: "206(4)-2"
    requirements:
      - qualified_custodian: true
      - account_statements: "QUARTERLY"
      - surprise_examination: "ANNUAL"

    audit_exception:
      deadline_days: 120  # After fiscal year end
      funds_of_funds_deadline: 180

  tax_reporting:
    form_1099_b:
      description: "Proceeds from broker transactions"
      cost_basis_reporting: true
      wash_sale_reporting: true

    form_1099_div:
      description: "Dividend income"
      categories:
        - "ORDINARY_DIVIDENDS"
        - "QUALIFIED_DIVIDENDS"
        - "CAPITAL_GAIN_DISTRIBUTIONS"
```

## Domain Model Elements

### Aggregates

```yaml
aggregates:
  - name: Portfolio
    root: true
    description: "Collection of investment positions with valuation and performance"
    entities:
      - Position
      - TaxLot
      - CashBalance
    value_objects:
      - PortfolioSummary
      - NAVSnapshot
      - PerformanceMetrics
    invariants:
      - "Sum of position values must equal calculated portfolio value"
      - "Cash balance must reflect settled transactions"
      - "NAV calculation must include all positions and liabilities"

  - name: Position
    description: "Holding in a specific security"
    entities:
      - TaxLot
    value_objects:
      - PositionValuation
      - UnrealizedGainLoss
      - CostBasis
    invariants:
      - "Position quantity equals sum of tax lot quantities"
      - "Total cost basis equals sum of lot cost bases"

  - name: CorporateAction
    description: "Company-initiated event affecting positions"
    entities:
      - CorporateActionElection  # For voluntary actions
    value_objects:
      - ActionTerms
      - ProcessingResult
    invariants:
      - "Mandatory actions must be processed by effective date"
      - "Position adjustments must maintain audit trail"

  - name: Security
    root: true
    description: "Financial instrument master data"
    value_objects:
      - SecurityIdentifiers
      - SecurityTerms
      - PricingParameters
```

### Entities

```yaml
entities:
  - name: Portfolio
    attributes:
      - portfolio_id: UUID
      - name: String
      - portfolio_type: PortfolioType
      - base_currency: CurrencyCode
      - inception_date: Date
      - benchmark_id: UUID
      - valuation_policy_id: UUID
      - status: PortfolioStatus

  - name: Position
    attributes:
      - position_id: UUID
      - portfolio_id: UUID
      - security_id: UUID
      - direction: PositionDirection  # LONG, SHORT
      - quantity: Decimal
      - market_value: Money
      - cost_basis: Money
      - unrealized_gain_loss: Money
      - valuation_date: Date

  - name: TaxLot
    attributes:
      - lot_id: UUID
      - position_id: UUID
      - acquisition_date: Date
      - quantity: Decimal
      - cost_per_unit: Money
      - total_cost: Money
      - cost_basis_method: CostBasisMethod
      - holding_period: HoldingPeriod
      - adjustments: List<LotAdjustment>

  - name: Transaction
    attributes:
      - transaction_id: UUID
      - portfolio_id: UUID
      - security_id: UUID
      - transaction_type: TransactionType
      - trade_date: Date
      - settlement_date: Date
      - quantity: Decimal
      - price: Money
      - gross_amount: Money
      - commission: Money
      - fees: Money
      - net_amount: Money
      - lot_selection_method: CostBasisMethod
```

### Value Objects

```yaml
value_objects:
  - name: SecurityIdentifiers
    attributes:
      - symbol: String
      - cusip: String
      - isin: String
      - sedol: String
      - figi: String

  - name: NAVSnapshot
    attributes:
      - valuation_date: Date
      - total_assets: Money
      - total_liabilities: Money
      - net_asset_value: Money
      - shares_outstanding: Decimal
      - nav_per_share: Money
      - change_from_prior: Money
      - change_percent: Decimal

  - name: PerformanceMetrics
    attributes:
      - period: PerformancePeriod
      - time_weighted_return: Decimal
      - money_weighted_return: Decimal
      - benchmark_return: Decimal
      - active_return: Decimal
      - tracking_error: Decimal
      - information_ratio: Decimal
      - sharpe_ratio: Decimal

  - name: CostBasis
    attributes:
      - method: CostBasisMethod
      - total_cost: Money
      - average_cost_per_unit: Money
      - adjusted_cost: Money
      - wash_sale_disallowed: Money

  - name: CorporateActionTerms
    attributes:
      - action_type: CorporateActionType
      - announcement_date: Date
      - ex_date: Date
      - record_date: Date
      - effective_date: Date
      - payment_date: Date
      - terms: Map<String, Any>
```

### Enumerations

```yaml
enumerations:
  - name: PortfolioType
    values:
      - INDIVIDUAL
      - JOINT
      - IRA
      - ROTH_IRA
      - TRUST
      - CORPORATE
      - HEDGE_FUND
      - MUTUAL_FUND
      - ETF

  - name: PositionDirection
    values:
      - LONG
      - SHORT

  - name: CostBasisMethod
    values:
      - FIFO
      - LIFO
      - AVERAGE_COST
      - SPECIFIC_ID
      - HIFO
      - LIFO
      - TAX_OPTIMIZED

  - name: CorporateActionType
    values:
      - CASH_DIVIDEND
      - STOCK_DIVIDEND
      - STOCK_SPLIT
      - REVERSE_SPLIT
      - MERGER_CASH
      - MERGER_STOCK
      - MERGER_MIXED
      - SPIN_OFF
      - RIGHTS_ISSUE
      - TENDER_OFFER
      - NAME_CHANGE
      - DELISTING

  - name: SecurityType
    values:
      - EQUITY
      - FIXED_INCOME
      - MUTUAL_FUND
      - ETF
      - OPTION
      - FUTURE
      - FORWARD
      - SWAP
      - CURRENCY
      - COMMODITY
```

## Patterns Identified

### 1. Tax Lot Tracking Pattern

Maintains individual acquisition records for tax optimization:

```yaml
pattern:
  name: "Tax Lot Tracking"
  problem: "Need to track individual purchase lots for tax reporting and optimization"
  solution: |
    Maintain separate lot records for each acquisition with:
    - Original cost basis
    - Acquisition date
    - Adjustment history
    - Disposal records with gain/loss

  implementation:
    on_purchase:
      - create_lot:
          quantity: transaction.quantity
          cost_per_unit: transaction.price + allocated_fees
          acquisition_date: transaction.settlement_date

    on_sale:
      - select_lots: cost_basis_method
      - reduce_lot_quantities: sold_amount
      - calculate_realized_gain_loss: proceeds - cost_basis
      - close_depleted_lots: true

    on_corporate_action:
      - adjust_lots: action_type
      - maintain_cost_basis_continuity: true
```

### 2. Mark-to-Market Valuation Pattern

Daily position revaluation with price sourcing hierarchy:

```yaml
pattern:
  name: "Mark-to-Market Valuation"
  problem: "Positions must be valued at current market prices daily"
  solution: |
    Implement price sourcing hierarchy with fallback options,
    special handling for illiquid/private securities,
    and audit trail of prices used.

  implementation:
    price_sourcing:
      - try: exchange_closing_price
      - fallback: pricing_service_evaluated
      - fallback: broker_mid_quote
      - fallback: fair_value_committee

    position_valuation:
      market_value: quantity * current_price
      unrealized_gl: market_value - cost_basis

    audit_trail:
      - price_source
      - price_timestamp
      - price_currency
      - fx_rate_if_converted
```

### 3. Corporate Action Processing Pattern

Event-driven position adjustments with timeline tracking:

```yaml
pattern:
  name: "Corporate Action Processing"
  problem: "Corporate events require position adjustments with specific timing"
  solution: |
    Track corporate action lifecycle (announcement through settlement),
    apply mandatory actions automatically,
    collect elections for voluntary actions,
    maintain full audit trail.

  lifecycle:
    announced:
      - record_action
      - determine_affected_positions
      - classify_mandatory_vs_voluntary

    ex_date:
      - for dividends: mark positions for entitlement
      - for splits: prepare adjustment records

    record_date:
      - snapshot positions for entitlement

    effective_date:
      - apply position adjustments
      - update cost bases
      - record income/expense

    payment_date:
      - settle cash components
      - deliver new securities
```

### 4. Performance Attribution Pattern

Decompose returns into allocation and selection effects:

```yaml
pattern:
  name: "Brinson Attribution"
  problem: "Need to explain sources of active return vs benchmark"
  solution: |
    Compare portfolio sector weights and returns to benchmark,
    decompose active return into allocation, selection, and interaction.

  calculation:
    inputs:
      - portfolio_sector_weights
      - portfolio_sector_returns
      - benchmark_sector_weights
      - benchmark_sector_returns

    outputs:
      allocation_effect: |
        SUM[(portfolio_weight - benchmark_weight) *
            (benchmark_sector_return - total_benchmark_return)]

      selection_effect: |
        SUM[benchmark_weight *
            (portfolio_sector_return - benchmark_sector_return)]

      interaction_effect: |
        SUM[(portfolio_weight - benchmark_weight) *
            (portfolio_sector_return - benchmark_sector_return)]
```

### 5. NAV Strike Pattern

End-of-day fund valuation with component aggregation:

```yaml
pattern:
  name: "NAV Strike"
  problem: "Calculate fund NAV at market close for pricing"
  solution: |
    Aggregate all asset values and liabilities,
    calculate NAV and NAV per share,
    handle late pricing and corrections.

  workflow:
    market_close:
      - collect_closing_prices
      - value_all_positions
      - calculate_accrued_income

    nav_calculation:
      total_assets: positions + cash + receivables + accruals
      total_liabilities: payables + fees + borrowings
      nav: total_assets - total_liabilities
      nav_per_share: nav / shares_outstanding

    publication:
      - validate_nav_change_threshold
      - approve_if_required
      - publish_to_data_vendors
      - record_in_history
```

## Sample YAML Configurations

### Portfolio Configuration

```yaml
# Portfolio type definition
portfolio_type:
  code: "HEDGE_FUND"
  name: "Hedge Fund Portfolio"
  description: "Long/short equity hedge fund"

  capabilities:
    long_positions: true
    short_positions: true
    margin_trading: true
    derivatives: true
    leverage_allowed: true
    max_leverage_ratio: 2.0

  valuation:
    frequency: "DAILY"
    nav_calculation: true
    pricing_sources:
      - "BLOOMBERG"
      - "REFINITIV"

  cost_basis:
    default_method: "SPECIFIC_ID"
    allowed_methods:
      - "FIFO"
      - "LIFO"
      - "SPECIFIC_ID"
      - "TAX_OPTIMIZED"

  performance:
    benchmarks:
      - "SP500_TR"
      - "HFRI_EQUITY_HEDGE"
    return_calculation:
      - "TWR"
      - "IRR"
    attribution: true

  reporting:
    investor_statements: "MONTHLY"
    regulatory:
      form_13f: true
      form_pf: true
```

### Security Master Configuration

```yaml
# Security definition - Equity
security:
  security_id: "SEC-AAPL-001"

  identifiers:
    symbol: "AAPL"
    cusip: "037833100"
    isin: "US0378331005"
    sedol: "2046251"
    figi: "BBG000B9XRY4"

  classification:
    security_type: "EQUITY"
    sub_type: "COMMON_STOCK"
    asset_class: "EQUITY"
    country: "US"
    currency: "USD"
    sector: "TECHNOLOGY"
    industry: "CONSUMER_ELECTRONICS"

  trading:
    primary_exchange: "NASDAQ"
    lot_size: 1
    tick_size: 0.01
    settlement_cycle: "T+2"
    fractional_eligible: true

  corporate_actions:
    dividend_eligible: true
    voting_rights: true

  pricing:
    price_source: "EXCHANGE"
    price_frequency: "REAL_TIME"

---
# Security definition - Bond
security:
  security_id: "SEC-MSFT-BOND-001"

  identifiers:
    cusip: "594918104"
    isin: "US5949181045"

  classification:
    security_type: "FIXED_INCOME"
    sub_type: "CORPORATE_BOND"
    asset_class: "FIXED_INCOME"
    country: "US"
    currency: "USD"

  fixed_income_terms:
    issuer: "Microsoft Corporation"
    face_value: 1000.00
    coupon_rate: 0.0375
    coupon_frequency: "SEMI_ANNUAL"
    coupon_dates:
      - "02-08"
      - "08-08"
    maturity_date: "2033-08-08"
    day_count: "30_360"

  credit:
    rating_sp: "AAA"
    rating_moodys: "Aaa"

  optionality:
    callable: false
    puttable: false
    convertible: false
```

### Corporate Action Configuration

```yaml
# Dividend processing configuration
corporate_action_config:
  action_type: "CASH_DIVIDEND"

  timeline:
    announcement_to_ex: 14  # days
    ex_to_record: 1
    record_to_payment: 20

  processing_rules:
    entitlement:
      position_date: "RECORD_DATE"
      quantity_type: "SETTLED"

    payment:
      - action: "CREATE_RECEIVABLE"
        trigger: "RECORD_DATE"
        amount: "position_quantity * dividend_per_share"

      - action: "SETTLE_CASH"
        trigger: "PAYMENT_DATE"
        account: "DIVIDEND_INCOME"

    tax_treatment:
      withholding:
        domestic: 0.00
        foreign_default: 0.30
        treaty_rates:
          UK: 0.15
          DE: 0.15
          JP: 0.15

---
# Stock split processing configuration
corporate_action_config:
  action_type: "STOCK_SPLIT"

  processing_rules:
    position_adjustment:
      - action: "MULTIPLY_QUANTITY"
        formula: "quantity * split_ratio"

      - action: "DIVIDE_COST_PER_SHARE"
        formula: "cost_per_share / split_ratio"

    lot_adjustment:
      apply_to_all_lots: true
      maintain_acquisition_dates: true
      maintain_holding_periods: true

    tax_impact:
      gain_loss_recognition: false
      cost_basis_preserved: true

    fractional_shares:
      handling: "CASH_IN_LIEU"
      calculation: "fractional_quantity * market_price"
```

### Performance Calculation Configuration

```yaml
# Performance calculation configuration
performance_config:
  portfolio_id: "PORT-001"

  return_methods:
    time_weighted:
      enabled: true
      method: "TRUE_TWR"  # or "MODIFIED_DIETZ"
      revaluation_triggers:
        - "LARGE_CASH_FLOW"  # > 10% of portfolio
        - "MONTH_END"
      large_flow_threshold: 0.10

    money_weighted:
      enabled: true
      method: "IRR"
      annualization: true

  periods:
    - MTD
    - QTD
    - YTD
    - "1_YEAR"
    - "3_YEAR"
    - "5_YEAR"
    - "SINCE_INCEPTION"

  attribution:
    enabled: true
    method: "BRINSON_FACHLER"
    levels:
      - "ASSET_CLASS"
      - "SECTOR"
      - "SECURITY"

  benchmarks:
    primary:
      index_id: "SP500_TR"
      name: "S&P 500 Total Return"
    secondary:
      index_id: "RUSSELL_1000"
      name: "Russell 1000"

  risk_metrics:
    - "STANDARD_DEVIATION"
    - "SHARPE_RATIO"
    - "SORTINO_RATIO"
    - "MAX_DRAWDOWN"
    - "TRACKING_ERROR"
    - "INFORMATION_RATIO"
    - "BETA"
    - "ALPHA"
```

### Valuation Policy Configuration

```yaml
# Valuation policy configuration
valuation_policy:
  policy_id: "VAL-DAILY-001"
  name: "Daily Mark-to-Market"

  schedule:
    frequency: "DAILY"
    valuation_time: "16:00"
    timezone: "America/New_York"
    business_days_only: true
    calendar: "NYSE"

  price_sources:
    equities:
      primary:
        source: "EXCHANGE"
        price_type: "CLOSE"
      fallback:
        - source: "BLOOMBERG"
          price_type: "LAST"
        - source: "REFINITIV"
          price_type: "EVALUATED"

    fixed_income:
      primary:
        source: "ICE"
        price_type: "EVALUATED"
      fallback:
        - source: "BLOOMBERG"
          price_type: "GENERIC"

    mutual_funds:
      source: "FUND_COMPANY"
      price_type: "NAV"

    derivatives:
      options:
        source: "OCC"
        price_type: "SETTLEMENT"
      futures:
        source: "EXCHANGE"
        price_type: "SETTLEMENT"

  stale_price_handling:
    threshold_days: 5
    action: "FLAG_FOR_REVIEW"
    escalation: "VALUATION_COMMITTEE"

  fx_rates:
    source: "WM_REUTERS"
    fixing_time: "16:00_LONDON"

  nav_calculation:
    include_accrued_income: true
    include_unsettled_trades: true
    accrue_management_fee: true

  validation:
    price_change_threshold: 0.15  # 15% daily move flags review
    nav_change_threshold: 0.05   # 5% NAV change flags review
```

## Integration Points

### Connection to Other Research Topics

| Topic | Integration Point |
|-------|-------------------|
| **01-Analysis Patterns** | Position pattern extends Account pattern; Tax lots implement Entry/Transaction patterns |
| **02-Reference Implementations** | Position type concepts apply to investment positions with additional valuation dimension |
| **03-BIAN Framework** | Maps to Securities Position Management, Portfolio Management service domains |
| **04-ISO20022 Messaging** | Corporate action messages (SEEV), Securities Settlement (SESE), Statement messages |
| **05-Deposit Products** | Cash positions in portfolio use deposit account patterns |
| **06-Credit Products** | Margin accounts link to credit facilities; Fixed income similarities |
| **07-Liquidity Management** | Portfolio cash sweeping to money market funds |
| **08-Fees, Billing & Pricing** | Management fees, performance fees, custody fees |
| **10-Technology Evaluation** | Event sourcing for position history; CQRS for valuation views |

### FIX Protocol Integration

The FIX (Financial Information eXchange) protocol provides standardized messaging for trading:

```yaml
fix_integration:
  supported_versions:
    - "4.2"
    - "4.4"
    - "5.0SP2"

  message_types:
    order_management:
      - "NewOrderSingle"      # Tag 35=D
      - "ExecutionReport"     # Tag 35=8
      - "OrderCancelRequest"  # Tag 35=F
      - "OrderCancelReplace"  # Tag 35=G

    allocation:
      - "AllocationInstruction"     # Tag 35=J
      - "AllocationReport"          # Tag 35=AS
      - "Confirmation"              # Tag 35=AK

    position:
      - "PositionReport"            # Tag 35=AP
      - "RequestForPositions"       # Tag 35=AN

  session_layer:
    heartbeat_interval: 30
    encryption: "TLS_1_3"
    sequence_number_handling: "STRICT"
```

### External System Integration

```yaml
external_integrations:
  market_data:
    - provider: "BLOOMBERG"
      protocol: "B-PIPE"
      data_types: ["REAL_TIME", "HISTORICAL", "REFERENCE"]

    - provider: "REFINITIV"
      protocol: "ELEKTRON"
      data_types: ["REAL_TIME", "NEWS", "ANALYTICS"]

  custodians:
    - name: "STATE_STREET"
      protocol: "SWIFT"
      messages: ["MT535", "MT536", "MT940"]

    - name: "BNY_MELLON"
      protocol: "PROPRIETARY_API"

  fund_administrators:
    data_exchange: "SFTP"
    formats: ["CSV", "XML", "SWIFT"]

  regulatory:
    sec_edgar:
      format: "XML"
      delivery: "HTTPS"

    finra:
      format: "FINRA_SPEC"
```

## Sources and References

1. [BNY Accounting Solutions for Investment Management](https://www.bny.com/corporate/global/en/solutions/platforms/data-and-analytics/accounting-solutions-investment-management.html)
2. [SS&C Advent Geneva Portfolio Management](https://www.advent.com/geneva/)
3. [Limina - Top 8 Portfolio Asset Management Software 2025](https://www.limina.com/blog/best-portfolio-asset-management-software)
4. [Corporate Finance Institute - Corporate Action Overview](https://corporatefinanceinstitute.com/resources/management/corporate-action/)
5. [FINRA - Corporate Actions by Public Companies](https://www.finra.org/investors/insights/corporate-actions-public-companies-what-you-should-know)
6. [Wikipedia - Corporate Action](https://en.wikipedia.org/wiki/Corporate_action)
7. [Wall Street Prep - Net Asset Value (NAV)](https://www.wallstreetprep.com/knowledge/net-asset-value-nav/)
8. [Investor.gov - Net Asset Value](https://www.investor.gov/introduction-investing/investing-basics/glossary/net-asset-value)
9. [Carta - Portfolio Valuation Guide](https://carta.com/learn/private-funds/management/portfolio-valuation/)
10. [Wikipedia - Financial Information eXchange](https://en.wikipedia.org/wiki/Financial_Information_eXchange)
11. [FIX Trading Community - Implementation Guide](https://www.fixtrading.org/implementation-guide/)
12. [Finance Strategists - Time-Weighted Return](https://www.financestrategists.com/wealth-management/investment-risk/time-weighted-return/)
13. [Wikipedia - Performance Attribution](https://en.wikipedia.org/wiki/Performance_attribution)
14. [Corporate Finance Institute - Money-Weighted Rate of Return](https://corporatefinanceinstitute.com/resources/wealth-management/money-weighted-rate-of-return-mwrr/)
15. [Charles Schwab - Cost Basis](https://www.schwab.com/learn/story/save-on-taxes-know-your-cost-basis)
16. [Vanguard - FIFO Cost Basis](https://investor.vanguard.com/investor-resources-education/taxes/cost-basis-first-in-first-out)
17. [Wall Street Prep - Long-Short Equity](https://www.wallstreetprep.com/knowledge/long-short-equity-investing/)
18. [SEC - Form 13F FAQ](https://www.sec.gov/rules-regulations/staff-guidance/division-investment-management-frequently-asked-questions/frequently-asked-questions-about-form-13f)
19. [Day Pitney - 2026 Annual Reporting for Investment Managers](https://www.daypitney.com/2026-annual-and-periodic-reporting-compliance-for-investment-managers)
20. [Fidelity - ETF NAV](https://www.fidelity.com/learning-center/investment-products/etf/etfs-nav)

## Open Questions

1. **Multi-Currency Handling**: How should FX translation be handled for positions in foreign currencies? Should unrealized FX gains/losses be tracked separately from investment gains/losses?

2. **Real-Time vs. End-of-Day**: What is the appropriate balance between real-time position updates and batch NAV calculations? How should intraday trading affect reported positions?

3. **Tax Lot Optimization**: Should the system provide automated tax lot selection optimization, or should this be a manual decision? What liability concerns exist around automated tax advice?

4. **Private Securities Valuation**: How should illiquid or private securities be valued when market prices are unavailable? What fair value hierarchy should be implemented?

5. **Performance Fee Crystallization**: How should high-water marks and performance fee accruals be modeled? What events trigger fee crystallization?

6. **Securities Lending**: Should the platform support securities lending operations? How should borrowed securities and lending income be tracked?

7. **Derivatives Complexity**: What level of derivative support is needed initially? Should complex structures like swaps and structured products be phase 2?

8. **Regulatory Scope**: Which jurisdictions' regulatory requirements should be prioritized? How should cross-border portfolios handle multiple regulatory regimes?

9. **Event Sourcing for Positions**: Should position history be implemented using event sourcing to support as-of-date queries and historical reconstruction?

10. **Integration Priority**: Which external integrations (FIX, market data, custodians) should be prioritized for initial implementation?
