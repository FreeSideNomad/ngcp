# ISO 20022 and Financial Messaging

## Summary

This research document provides comprehensive analysis of ISO 20022 financial messaging standards relevant to building a modern account management and transaction processing system. ISO 20022 is the global standard for financial messaging, providing structured XML-based message formats that enable interoperability across financial institutions worldwide.

The document covers the three main message categories essential for corporate banking: CAMT (Cash Management) for account statements and notifications, PACS (Payments Clearing and Settlement) for interbank transfers, and PAIN (Payment Initiation) for customer-originated payments. Understanding these standards is critical for building export/import interfaces that enable seamless integration with banking systems.

**Key Findings:**
- ISO 20022 provides a rich, structured data model that supersedes legacy MT formats (MT940, MT950, etc.)
- The standard uses a hierarchical Bank Transaction Code system with Domain/Family/Subfamily for universal transaction categorization
- Multi-currency and cross-border payments require specific data elements defined by BIS/CPMI harmonization requirements
- Migration deadline for payment messages was November 2025; reporting messages (MT940/950) extended to November 2028

---

## Research Questions Addressed

### 1. What data structures are needed for ISO 20022 compliance?

**Answer:** ISO 20022 uses a comprehensive data dictionary with the following core structures:

- **Business Components**: Reusable entities like Party, Account, CashEntry, TradeTransaction
- **Message Components**: Building blocks for specific messages with defined cardinality
- **External Code Sets**: Externalized code lists for balance types, transaction codes, purpose codes
- **Data Types**: Standardized formats for amounts, dates, identifiers

Key data structures required:
- Party identification (persons, organizations, financial institutions)
- Account identification (IBAN, proprietary, other schemes)
- Amount with currency (ISO 4217 codes)
- Balance types with credit/debit indicators
- Transaction codes (3-level hierarchy)
- Remittance information (structured and unstructured)
- Date/time stamps (booking, value dates)

### 2. How do CAMT messages model account statements?

**Answer:** CAMT.053 (Bank to Customer Statement) uses a hierarchical structure:

```
Document
  └── BkToCstmrStmt (Bank to Customer Statement)
        └── GrpHdr (Group Header) - A-Level
        │     ├── MsgId (Message Identification)
        │     └── CreDtTm (Creation Date Time)
        └── Stmt (Statement) - B-Level
              ├── Id (Statement ID)
              ├── Acct (Account)
              ├── Bal[] (Balance array)
              │     ├── Tp/CdOrPrtry/Cd (Balance Type Code)
              │     ├── Amt (Amount with Currency)
              │     └── CdtDbtInd (Credit/Debit Indicator)
              └── Ntry[] (Entry array) - C-Level
                    ├── Amt (Amount)
                    ├── CdtDbtInd (Credit/Debit Indicator)
                    ├── Sts (Status)
                    ├── BookgDt (Booking Date)
                    ├── ValDt (Value Date)
                    ├── BkTxCd (Bank Transaction Code)
                    └── NtryDtls (Entry Details) - D-Level
                          └── TxDtls (Transaction Details)
                                ├── Refs (References)
                                ├── RltdPties (Related Parties)
                                └── RmtInf (Remittance Information)
```

### 3. What transaction codes (BTCs) are relevant?

**Answer:** ISO 20022 Bank Transaction Codes use a 3-level hierarchy:

- **Domain** (highest): Business area (PMNT, SECU, ACMT, etc.)
- **Family** (medium): Type of transaction within domain
- **Sub-Family** (lowest): Specific transaction variant

Common domains and their key codes are detailed in the Business Transaction Codes section below.

### 4. How to support multi-bank and cross-border scenarios?

**Answer:** BIS/CPMI has defined 12 harmonized data requirements for cross-border payments:

1. Debtor/Creditor identification with structured addresses
2. Amount and currency as instructed by payer
3. Currency conversion details
4. Interbank settlement amount
5. Charges information (deducted or added)
6. End-to-end tracking via UETR (Unique End-to-End Transaction Reference)
7. Intermediary agent chain identification
8. Regulatory reporting requirements
9. Purpose codes for compliance
10. Remittance information (structured preferred)
11. Account identification (BIC, IBAN, LEI)
12. Processing timestamps

---

## Key Findings

### ISO 20022 Overview

ISO 20022 is a multi-part International Standard prepared by ISO Technical Committee TC68 (Financial Services). It provides:

- **Repository**: Central data dictionary with business components and message definitions
- **Methodology**: Rules for creating new messages and extending existing ones
- **XML Schemas (XSD)**: Machine-readable message definitions
- **Message Catalog**: Complete set of standardized financial messages

**Key Benefits over Legacy Formats:**
- Structured data enables automated processing and reconciliation
- Unlimited remittance details (vs. 2,000 char limit in MT950)
- Standardized transaction codes independent of bank/country
- Rich party identification with multiple identifier types
- Support for regulatory reporting and compliance

**Migration Timeline:**
- November 2025: Payment instructions (MT103, MT202) replaced by ISO 20022 equivalents
- November 2026: Only structured/hybrid addresses allowed
- November 2027: BIS/CPMI harmonization requirements effective
- November 2028: Reporting messages (MT940/MT950) withdrawal

---

### Message Categories

#### CAMT (Cash Management)

Cash Management messages enable account owners to receive information about their accounts from account servicers (banks).

| Message | Name | Purpose | Replaces |
|---------|------|---------|----------|
| camt.052 | Bank to Customer Account Report | Intraday account report with near real-time visibility | MT942 |
| camt.053 | Bank to Customer Statement | End-of-day statement with all booked entries | MT940/MT950 |
| camt.054 | Bank to Customer Debit/Credit Notification | Real-time notification of specific debits/credits | MT900/MT910 |
| camt.055 | Customer Payment Cancellation Request | Request to cancel a payment instruction | MT192 |
| camt.056 | FI to FI Payment Cancellation Request | Bank-to-bank cancellation request | MT192/MT292 |
| camt.057 | Notification to Receive | Advice of incoming payment | MT210 |
| camt.060 | Account Reporting Request | Request for statement/report | MT920 |
| camt.026 | Unable to Apply | Request for additional information | - |
| camt.029 | Resolution of Investigation | Outcome of cancellation request | - |
| camt.110 | Investigation Request | E&I investigation request | - |
| camt.111 | Investigation Response | E&I investigation response | - |

**camt.052 - Intraday Report Specifics:**
- Provides near real-time visibility into account activity
- Balance information is optional (vs. mandatory in camt.053)
- Contains running balance (ITBD - Interim Booked Balance)
- Can be triggered by camt.060 request or scheduled delivery

**camt.053 - Bank Statement Specifics:**
- Complete prior-day statement with all booked entries
- Mandatory balance information (OPBD, CLBD)
- Current version: camt.053.001.13 (BankToCustomerStatementV13)
- Supports pagination for large statements

**camt.054 - Notification Specifics:**
- Real-time notification per transaction
- No balance information included
- Structure similar to camt.052/053 for consistency
- Used by FedNow, RT1, TIPS for instant payment notifications

#### PACS (Payments Clearing and Settlement)

PACS messages facilitate payment processing between financial institutions.

| Message | Name | Purpose |
|---------|------|---------|
| pacs.002 | FI to FI Payment Status Report | Status of payment instruction |
| pacs.004 | Payment Return | Return of payment that cannot be completed |
| pacs.008 | FI to FI Customer Credit Transfer | Interbank credit transfer instruction |
| pacs.009 | FI to FI Credit Transfer | Bank-to-bank credit transfer |
| pacs.028 | FI to FI Payment Status Request | Request status of payment |

**pacs.008 Key Elements:**
- Group Header with message identification
- Credit Transfer Transaction Information array
- Debtor/Debtor Agent identification
- Creditor/Creditor Agent identification
- Intermediary Agent chain (up to 3)
- Settlement information
- Remittance information

**pacs.002 Status Codes:**
- ACSP: Accepted Settlement in Process
- ACCC: Accepted Settlement Completed (final positive)
- PDNG: Pending
- RJCT: Rejected (with reason code)

**pacs.004 Return Handling:**
- Uses same UETR as original message for tracking
- Includes reason code (e.g., AC04 = Account Closed)
- Return chain identifies all parties involved in return flow

#### PAIN (Payment Initiation)

PAIN messages enable customers to initiate payments with their banks.

| Message | Name | Purpose |
|---------|------|---------|
| pain.001 | Customer Credit Transfer Initiation | Customer payment instruction |
| pain.002 | Customer Payment Status Report | Status of customer payment |
| pain.007 | Customer Payment Reversal | Request to reverse a payment |
| pain.008 | Customer Direct Debit Initiation | Direct debit instruction |
| pain.013 | Creditor Payment Activation Request | Request for Payment (RfP) |
| pain.014 | Creditor Payment Activation Request Status | RfP status response |

**pain.001 Structure:**
```
CustomerCreditTransferInitiation
  └── GrpHdr (Group Header)
  │     ├── MsgId (Message Identification)
  │     ├── CreDtTm (Creation Date Time)
  │     └── NbOfTxs (Number of Transactions)
  └── PmtInf[] (Payment Information) - Debit Side
        ├── PmtInfId (Payment Info Identification)
        ├── PmtMtd (Payment Method: CHK, TRF, TRA)
        ├── ReqdExctnDt (Requested Execution Date)
        ├── Dbtr (Debtor)
        ├── DbtrAcct (Debtor Account)
        ├── DbtrAgt (Debtor Agent/Bank)
        └── CdtTrfTxInf[] (Credit Transfer Transaction Info)
              ├── PmtId (Payment Identification)
              │     ├── InstrId (Instruction ID)
              │     └── EndToEndId (End-to-End ID)
              ├── Amt (Amount)
              ├── CdtrAgt (Creditor Agent/Bank)
              ├── Cdtr (Creditor)
              ├── CdtrAcct (Creditor Account)
              └── RmtInf (Remittance Information)
```

**pain.002 Status Tracking:**
- Provides status at group level or individual transaction level
- Uses ExternalPaymentTransactionStatus1Code
- Key status codes: ACTC (Accepted Technical), ACCP (Accepted Customer Profile), ACSP (Accepted Settlement in Process), ACSC (Accepted Settlement Completed), RJCT (Rejected)

---

### Data Model Requirements

#### Party Identification Model

```yaml
Party:
  name: string                    # Full name
  postal_address:                 # Structured address
    address_type: enum            # ADDR, PBOX, HOME, BIZZ, MLTO, DLVY
    department: string
    sub_department: string
    street_name: string
    building_number: string
    building_name: string
    floor: string
    post_box: string
    room: string
    post_code: string
    town_name: string
    town_location_name: string
    district_name: string
    country_sub_division: string
    country: string               # ISO 3166-1 alpha-2
    address_line: string[7]       # Alternative unstructured (max 7 lines)
  identification:
    organisation_id:              # For legal entities
      any_bic: string             # BIC or BEI
      lei: string                 # Legal Entity Identifier
      other:                      # Other schemes
        id: string
        scheme_name:
          code: string            # External scheme code
          proprietary: string
        issuer: string
    private_id:                   # For individuals
      date_and_place_of_birth:
        birth_date: date
        province_of_birth: string
        city_of_birth: string
        country_of_birth: string
      other:                      # ID documents
        id: string
        scheme_name:
          code: string            # ARNU, CCPT, CUST, DRLC, etc.
          proprietary: string
        issuer: string
  country_of_residence: string    # ISO 3166-1 alpha-2
  contact_details:
    name_prefix: string
    name: string
    phone_number: string
    mobile_number: string
    fax_number: string
    email_address: string
    email_purpose: string
    job_title: string
    responsibility: string
    department: string
    other:
      channel_type: string
      id: string
```

#### Financial Institution Identification Model

```yaml
FinancialInstitution:
  bicfi: string                   # BIC (8 or 11 characters)
  clearing_system_member_id:
    clearing_system_id:
      code: string                # External code (e.g., USABA for Fed)
      proprietary: string
    member_id: string             # Routing/sort code
  lei: string                     # Legal Entity Identifier
  name: string
  postal_address: PostalAddress   # Same as Party
  other:
    id: string
    scheme_name:
      code: string
      proprietary: string
    issuer: string
```

#### Account Identification Model

```yaml
Account:
  id:
    iban: string                  # International Bank Account Number
    other:
      id: string                  # Proprietary account number
      scheme_name:
        code: string              # BBAN, CUID, UPIC, etc.
        proprietary: string
      issuer: string
  type:
    code: string                  # CACC, CASH, CHAR, CISH, COMM, etc.
    proprietary: string
  currency: string                # ISO 4217 currency code
  name: string                    # Account name/alias
  proxy:                          # Account alias/proxy
    type:
      code: string
      proprietary: string
    id: string
  owner: Party                    # Account owner
  servicer: FinancialInstitution  # Account servicing bank
```

#### Entry/Transaction Model

```yaml
Entry:
  entry_reference: string         # Bank's reference for entry
  amount:
    value: decimal
    currency: string              # ISO 4217
  credit_debit_indicator: enum    # CRDT, DBIT
  reversal_indicator: boolean
  status:
    code: string                  # BOOK, PDNG, INFO, FUTR
  booking_date:
    date: date
    date_time: datetime
  value_date:
    date: date
    date_time: datetime
  account_servicer_reference: string
  availability:
    date: date
    number_of_days: integer
    actual_date: date
  bank_transaction_code:
    domain:
      code: string                # PMNT, SECU, ACMT, etc.
      family:
        code: string              # Family code
        sub_family_code: string   # Sub-family code
    proprietary:
      code: string
      issuer: string
  commission_waiver_indicator: boolean
  additional_info_indicator:
    message_name_id: string
    message_id: string
  amount_details:                 # For FX transactions
    instructed_amount:
      amount: decimal
      currency: string
    transaction_amount:
      amount: decimal
      currency: string
    currency_exchange:
      source_currency: string
      target_currency: string
      unit_currency: string
      exchange_rate: decimal
      contract_id: string
      quotation_date: datetime
  charges:
    total_charges_and_tax_amount: decimal
    charges_records:
      - amount: decimal
        credit_debit_indicator: enum
        type:
          code: string
          proprietary: string
        rate: decimal
        bearer: enum              # DEBT, CRED, SHAR, SLEV
        agent: FinancialInstitution
        tax:
          id: string
          rate: decimal
          amount: decimal
  technical_input_channel:
    code: string                  # FAXI, EDIC, EMAL, etc.
    proprietary: string
  interest:
    type:
      code: string                # INDY, OVRN
      proprietary: string
    rate:
      type: enum                  # FIXE, FLEX, BAND
      validity_range:
        amount: decimal
        currency: string
        credit_debit_indicator: enum
      rate: decimal
    from_to_date:
      from_date: date
      to_date: date
    reason: string
    tax:
      id: string
      rate: decimal
      amount: decimal
  card_transaction:
    card:
      plain_card_data:
        pan: string
        card_sequence_number: string
        effective_date: date
        expiry_date: date
      card_brand: string
      card_product_type:
        code: string
        proprietary: string
    point_of_interaction:
      type:
        code: string              # ECOM, ATM, POS, etc.
        proprietary: string
      id: string
      component:
        type: string
        id: string
      capability: string
    transaction_date_time: datetime
  entry_details:                  # Can be multiple for batch
    - batch:
        message_id: string
        payment_info_id: string
        number_of_transactions: integer
        total_amount: decimal
        credit_debit_indicator: enum
      transaction_details:        # Individual transactions
        - references:
            message_id: string
            account_servicer_ref: string
            payment_info_id: string
            instruction_id: string
            end_to_end_id: string
            transaction_id: string
            mandate_id: string
            cheque_number: string
            clearing_system_ref: string
            account_owner_transaction_id: string
            account_servicer_transaction_id: string
            market_infrastructure_transaction_id: string
            processing_id: string
            proprietary:
              type: string
              reference: string
          amount_details: AmountDetails
          availability: Availability
          bank_transaction_code: BankTransactionCode
          charges: Charges
          interest: Interest
          related_parties:
            initiating_party: Party
            debtor: Party
            debtor_account: Account
            ultimate_debtor: Party
            creditor: Party
            creditor_account: Account
            ultimate_creditor: Party
            trading_party: Party
            proprietary:
              - type: string
                party: Party
          related_agents:
            debtor_agent: FinancialInstitution
            creditor_agent: FinancialInstitution
            intermediary_agent1: FinancialInstitution
            intermediary_agent2: FinancialInstitution
            intermediary_agent3: FinancialInstitution
            receiving_agent: FinancialInstitution
            delivering_agent: FinancialInstitution
            issuing_agent: FinancialInstitution
            settlement_place: FinancialInstitution
            proprietary:
              - type: string
                agent: FinancialInstitution
          local_instrument:
            code: string
            proprietary: string
          purpose:
            code: string          # External purpose code
            proprietary: string
          related_remittance_info:
            remittance_id: string
            remittance_location_details:
              method: enum        # FAXI, EDIC, EMAL, POST, SMSM, URID
              electronic_address: string
              postal_address: PostalAddress
          remittance_info:
            unstructured: string[140]
            structured:
              - referred_document_info:
                  type:
                    code_or_proprietary:
                      code: string  # MSIN, CNFA, DNFA, CINV, etc.
                      proprietary: string
                    issuer: string
                  number: string
                  related_date: date
                  line_details:
                    - id: string
                      description: string
                      amount: decimal
                creditor_reference_info:
                  type:
                    code_or_proprietary:
                      code: string  # RADM, RPIN, FXDR, DISP, etc.
                      proprietary: string
                    issuer: string
                  reference: string
                invoicer: Party
                invoicee: Party
                tax_remittance:
                  creditor:
                    tax_id: string
                    registration_id: string
                    tax_type: string
                  debtor:
                    tax_id: string
                    registration_id: string
                    authorization_title: string
                  ultimate_debtor:
                    tax_id: string
                    registration_id: string
                  administration_zone: string
                  reference_number: string
                  method: string
                  total_taxable_base_amount: decimal
                  total_tax_amount: decimal
                  date: date
                  sequence_number: integer
                  records:
                    - type: string
                      category: string
                      category_details: string
                      debtor_status: string
                      certificate_id: string
                      forms_code: string
                      period:
                        year: integer
                        type: enum
                        from_to_date:
                          from_date: date
                          to_date: date
                      tax_amount:
                        rate: decimal
                        taxable_base_amount: decimal
                        total_amount: decimal
                        details:
                          - period:...
                            amount: decimal
                      additional_info: string
                garnishment_remittance:
                  type:
                    code_or_proprietary:
                      code: string
                      proprietary: string
                    issuer: string
                  garnishee: Party
                  garnishment_administrator: Party
                  reference_number: string
                  date: date
                  remitted_amount: decimal
                  family_medical_insurance_indicator: boolean
                  member_family_indicator: boolean
                additional_remittance_info: string[3]
          related_dates:
            acceptance_date_time: datetime
            trade_activity_contractual_settlement_date: date
            trade_date: date
            interbank_settlement_date: date
            start_date: date
            end_date: date
            transaction_date_time: datetime
            proprietary:
              - type: string
                date:
                  date: date
                  date_time: datetime
          related_price:
            deal_price:
              type: enum          # BIDE, OFFR, DEAL, CONT, etc.
              price:
                amount_price:
                  amount_type: enum
                  price_value: decimal
                rate: decimal
            proprietary:
              - type: string
                price: decimal
          related_quantities:
            quantity:
              unit: decimal
              face_amount: decimal
              amortised_value: decimal
            proprietary:
              - type: string
                quantity: string
          financial_instrument_id:
            isin: string
            other:
              - id: string
                type:
                  code: string
                  proprietary: string
                description: string
          tax:
            creditor:
              tax_id: string
              registration_id: string
              tax_type: string
            debtor:
              tax_id: string
              registration_id: string
              authorization_title: string
            ultimate_debtor:
              tax_id: string
              registration_id: string
            administration_zone: string
            reference_number: string
            method: string
            total_taxable_base_amount: decimal
            total_tax_amount: decimal
            date: date
            sequence_number: integer
            records:
              - type: string
                category: string
                category_details: string
                debtor_status: string
                certificate_id: string
                forms_code: string
                period:...
                tax_amount:...
                additional_info: string
          return_info:
            original_bank_transaction_code: BankTransactionCode
            originator: Party
            reason:
              code: string        # External return reason code
              proprietary: string
            additional_info: string
          corporate_action:
            code: string
            number: string
            proprietary: string
          safekeeping_account:
            id: string
            type:
              code: string
              proprietary: string
            name: string
          cash_deposit:
            - note_denomination:
                value: decimal
                number: integer
              currency: string
              amount: decimal
          supplementary_data:
            - place_and_name: string
              envelope: any
```

#### Balance Model

```yaml
Balance:
  type:
    code_or_proprietary:
      code: string                # OPBD, CLBD, ITBD, PRCD, CLAV, OPAV, etc.
      proprietary: string
    sub_type:
      code: string
      proprietary: string
  credit_line:
    included: boolean
    type:
      code: string
      proprietary: string
    amount:
      value: decimal
      currency: string
    date_time: datetime
  amount:
    value: decimal
    currency: string
  credit_debit_indicator: enum    # CRDT, DBIT
  date:
    date: date
    date_time: datetime
  availability:
    - date: date
      amount:
        value: decimal
        currency: string
      credit_debit_indicator: enum
```

**Balance Type Codes:**

| Code | Name | Description |
|------|------|-------------|
| OPBD | Opening Booked | Balance at beginning of statement period |
| CLBD | Closing Booked | Balance at end of statement period |
| PRCD | Previously Closed | Balance at previous close (must equal current OPBD) |
| ITBD | Interim Booked | Running balance during business day |
| OPAV | Opening Available | Available balance at period start |
| CLAV | Closing Available | Available balance at period end |
| ITAV | Interim Available | Available balance during business day |
| FWAV | Forward Available | Balance available in future |
| XPCD | Expected | Expected/projected balance |
| INFO | Information | For informational purposes only |

---

### Business Transaction Codes

The ISO 20022 Bank Transaction Code (BTC) structure provides a harmonized, global taxonomy for categorizing transactions.

#### Structure

```
BkTxCd
  ├── Domn (Domain)
  │     ├── Cd (Domain Code)
  │     └── Fmly (Family)
  │           ├── Cd (Family Code)
  │           └── SubFmlyCd (Sub-Family Code)
  └── Prtry (Proprietary)
        ├── Cd (Bank's own code)
        └── Issr (Issuer identification)
```

#### Domain Codes

| Domain | Code | Description |
|--------|------|-------------|
| Payments | PMNT | Payment transactions |
| Securities | SECU | Securities transactions |
| Account Management | ACMT | Account management |
| Cash Management | CAMT | Cash management |
| Derivatives | DERV | Derivatives transactions |
| Loans & Deposits | LDOS | Loans, deposits, syndications |
| Trade Services | TRAD | Trade services |
| Foreign Exchange | FORX | FX transactions |
| Precious Metals | PMET | Precious metals |
| Extended Domain | XTND | Extended/other |

#### Payments Domain (PMNT) - Families and Sub-Families

**Received Credit Transfers (RCDT)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Domestic Credit Transfer | DMCT | Domestic credit transfer received |
| Cross-Border Credit Transfer | XBCT | Cross-border credit transfer received |
| Standing Order | STDO | Standing order credit received |
| Treasury Credit Transfer | TRPT | Treasury/priority payment received |
| Book Transfer | BOOK | Internal/book transfer |
| SEPA Credit Transfer | ESCT | SEPA credit transfer |
| Instant Credit Transfer | INST | Real-time/instant payment |

**Issued Credit Transfers (ICDT)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Domestic Credit Transfer | DMCT | Domestic credit transfer issued |
| Cross-Border Credit Transfer | XBCT | Cross-border credit transfer issued |
| Standing Order | STDO | Standing order debit |
| Salary Payment | SALA | Salary/payroll payment |
| Treasury Credit Transfer | TRPT | Treasury/priority payment issued |
| Book Transfer | BOOK | Internal/book transfer |
| SEPA Credit Transfer | ESCT | SEPA credit transfer |
| Instant Credit Transfer | INST | Real-time/instant payment |

**Received Direct Debits (RDDT)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Direct Debit | DDTE | Direct debit received |
| SEPA Core Direct Debit | ESDD | SEPA SDD Core |
| SEPA B2B Direct Debit | BBDD | SEPA SDD Business-to-Business |

**Issued Direct Debits (IDDT)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Direct Debit | DDTE | Direct debit issued |
| SEPA Core Direct Debit | ESDD | SEPA SDD Core collection |
| SEPA B2B Direct Debit | BBDD | SEPA SDD B2B collection |

**Received Cheques (RCHQ)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Cheque | CHKD | Cheque deposit |
| Certified Cheque | CCHQ | Certified cheque |
| Cashier's Cheque | CASH | Cashier's/bank cheque |
| Draft | DRFT | Bank draft |

**Issued Cheques (ICHQ)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Cheque | CHKD | Cheque issued/paid |
| Certified Cheque | CCHQ | Certified cheque paid |

**Card Payments (CCRD)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Card Payment | POSD | Point of sale debit |
| Card Credit | POSC | Point of sale credit |
| Cash Withdrawal | CWDL | ATM cash withdrawal |
| Cash Deposit | CDPT | ATM cash deposit |

**Miscellaneous Credit Operations (MCOP)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Interest | INTR | Interest received |
| Dividend | DIVD | Dividend received |
| Fee Reversal | FEES | Fee reversal/refund |
| Tax Refund | TAXS | Tax refund |
| Other | OTHR | Other credit |

**Miscellaneous Debit Operations (MDOP)**
| Sub-Family | Code | Description |
|------------|------|-------------|
| Interest | INTR | Interest paid |
| Bank Fees | FEES | Bank charges/fees |
| Taxes | TAXS | Tax payment |
| Other | OTHR | Other debit |

**XML Example:**
```xml
<BkTxCd>
  <Domn>
    <Cd>PMNT</Cd>
    <Fmly>
      <Cd>RCDT</Cd>
      <SubFmlyCd>XBCT</SubFmlyCd>
    </Fmly>
  </Domn>
</BkTxCd>
```

#### Account Management Domain (ACMT) - Families

| Family | Code | Description |
|--------|------|-------------|
| Opening | OPNG | Account opening |
| Closing | CLSG | Account closing |
| Miscellaneous Credit | MCOP | Misc account credits (interest, adjustments) |
| Miscellaneous Debit | MDOP | Misc account debits (fees, adjustments) |

---

### Multi-Currency Support

#### Currency Exchange Data Elements

```yaml
CurrencyExchange:
  source_currency: string         # ISO 4217 original currency
  target_currency: string         # ISO 4217 converted currency
  unit_currency: string           # Currency for exchange rate quote
  exchange_rate: decimal          # Rate applied
  contract_identification: string # FX contract reference
  quotation_date: datetime        # When rate was quoted
```

#### Multi-Currency Amount Details

For FX transactions, the Entry/Transaction includes multiple amount representations:

```yaml
AmountDetails:
  instructed_amount:              # Amount as requested by payer
    currency: string
    value: decimal
  transaction_amount:             # Amount in account currency
    currency: string
    value: decimal
  counter_value_amount:           # Amount in alternative currency
    currency: string
    value: decimal
  announced_posting_amount:       # Amount announced to payee
    currency: string
    value: decimal
  proprietary_amount:             # Bank-specific amount types
    - type: string
      amount:
        currency: string
        value: decimal
```

#### Charges in Multi-Currency Context

```yaml
Charges:
  total_charges_and_tax_amount:
    currency: string
    value: decimal
  records:
    - amount:
        currency: string          # Currency of charge
        value: decimal
      credit_debit_indicator: enum
      bearer: enum                # Who pays: DEBT, CRED, SHAR, SLEV
      charge_type:
        code: string              # External charge type code
        proprietary: string
      rate: decimal               # Percentage if applicable
      agent: FinancialInstitution # Institution applying charge
      tax:
        identification: string
        rate: decimal
        amount:
          currency: string
          value: decimal
```

---

### Cross-Border Considerations

#### BIS/CPMI Harmonized Data Requirements

The BIS Committee on Payments and Market Infrastructures (CPMI) has defined 12 specific data requirements for cross-border payments, effective end-2027:

1. **Debtor Identification** - Full name, structured address, LEI (if available)
2. **Debtor Account** - IBAN or account number with scheme
3. **Debtor Agent** - BIC or clearing system member ID
4. **Creditor Identification** - Full name, structured address, LEI (if available)
5. **Creditor Account** - IBAN or account number with scheme
6. **Creditor Agent** - BIC or clearing system member ID
7. **Intermediary Agents** - Complete chain with BICs
8. **Amount and Currency** - As instructed by payer
9. **Currency Conversion** - Source, target currencies, rate applied
10. **Charges** - Amount, who paid, which institution
11. **End-to-End Reference** - UETR for unique tracking
12. **Remittance Information** - Structured preferred, min 140 chars unstructured

#### Address Requirements

From November 2026, only structured or hybrid addresses are permitted:

```yaml
StructuredAddress:             # Fully structured
  street_name: string
  building_number: string
  building_name: string
  floor: string
  post_box: string
  post_code: string
  town_name: string            # Required
  country_sub_division: string
  country: string              # Required (ISO 3166-1 alpha-2)

HybridAddress:                 # Mixed format
  street_name: string          # Optional structured elements
  building_number: string
  town_name: string            # Required
  country: string              # Required
  address_line: string[7]      # Unstructured portion
```

#### Regulatory Reporting

```yaml
RegulatoryReporting:
  debit_credit_reporting_indicator: enum  # CRED, DEBT, BOTH
  authority:
    name: string
    country: string            # ISO 3166-1 alpha-2
  details:
    - type: string             # Regulatory requirement type
      date: date
      country: string
      code: string             # Regulatory code
      amount:
        currency: string
        value: decimal
      information: string[10]  # Up to 10 information lines
```

#### Purpose Codes

External purpose codes (ExternalPurpose1Code) categorize payment reasons for regulatory compliance:

| Category | Examples | Description |
|----------|----------|-------------|
| Commercial | GDDS, SCVE | Goods, services |
| Financial | INTC, DIVD | Interest, dividends |
| Investment | RINP, HLRP | Real estate, loans |
| Trade Finance | ITRP, LSRV | Import/export |
| Payroll | SALA, PENS | Salary, pension |
| Tax | TAXS, ESTX | Tax payments |
| Personal | FAMI, ALMY | Family support |
| Government | GOVT, BENE | Government payments |

**Category Purpose Codes (common):**

| Code | Name | Usage |
|------|------|-------|
| SALA | Salary Payment | Payroll transactions |
| PENS | Pension Payment | Pension disbursements |
| SUPP | Supplier Payment | Trade payables |
| TRAD | Trade | General trade transactions |
| TAXS | Tax Payment | Tax remittances |
| DIVI | Dividend | Dividend payments |
| INTC | Intra-Company | Inter-company transfers |
| CASH | Cash Management | Treasury/cash management |
| LOAN | Loan | Loan disbursements/repayments |

---

## Domain Model Elements

Based on ISO 20022 message structures, the following domain model elements are required for an internal system:

### Core Entities

```
┌─────────────────────────────────────────────────────────────────┐
│                         PARTY                                    │
│  - party_id (internal)                                          │
│  - party_type (INDIVIDUAL, ORGANISATION, FINANCIAL_INSTITUTION)│
│  - name                                                          │
│  - identifiers[] (BIC, LEI, TAX_ID, etc.)                       │
│  - addresses[]                                                   │
│  - contact_details                                              │
└─────────────────────────────────────────────────────────────────┘
           │
           │ owns
           ▼
┌─────────────────────────────────────────────────────────────────┐
│                        ACCOUNT                                   │
│  - account_id (internal)                                        │
│  - account_identifiers[] (IBAN, BBAN, proprietary)             │
│  - account_type                                                 │
│  - currency                                                      │
│  - status                                                        │
│  - servicer (FinancialInstitution)                             │
└─────────────────────────────────────────────────────────────────┘
           │
           │ has
           ▼
┌─────────────────────────────────────────────────────────────────┐
│                        BALANCE                                   │
│  - balance_id (internal)                                        │
│  - account_id (FK)                                              │
│  - balance_type (OPBD, CLBD, ITBD, CLAV, etc.)                 │
│  - amount                                                        │
│  - currency                                                      │
│  - credit_debit_indicator                                       │
│  - date/datetime                                                │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                     STATEMENT                                    │
│  - statement_id (internal)                                      │
│  - account_id (FK)                                              │
│  - statement_type (END_OF_DAY, INTRADAY, NOTIFICATION)         │
│  - sequence_number                                              │
│  - from_date                                                     │
│  - to_date                                                       │
│  - creation_datetime                                            │
│  - balances[]                                                   │
│  - entries[]                                                     │
└─────────────────────────────────────────────────────────────────┘
           │
           │ contains
           ▼
┌─────────────────────────────────────────────────────────────────┐
│                        ENTRY                                     │
│  - entry_id (internal)                                          │
│  - statement_id (FK)                                            │
│  - entry_reference                                              │
│  - amount                                                        │
│  - currency                                                      │
│  - credit_debit_indicator                                       │
│  - status (BOOK, PDNG, INFO, FUTR)                             │
│  - booking_date                                                  │
│  - value_date                                                    │
│  - bank_transaction_code                                        │
│  - entry_details[]                                              │
└─────────────────────────────────────────────────────────────────┘
           │
           │ contains
           ▼
┌─────────────────────────────────────────────────────────────────┐
│                 TRANSACTION_DETAIL                               │
│  - transaction_id (internal)                                    │
│  - entry_id (FK)                                                │
│  - references (end_to_end_id, instruction_id, etc.)            │
│  - amount_details (instructed, transaction, FX)                │
│  - related_parties (debtor, creditor, ultimates)               │
│  - related_agents (debtor_agent, creditor_agent, intermediaries)│
│  - purpose                                                       │
│  - remittance_information                                       │
│  - charges                                                       │
│  - return_info                                                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│               BANK_TRANSACTION_CODE                              │
│  - code_id (internal)                                           │
│  - domain_code                                                   │
│  - family_code                                                   │
│  - sub_family_code                                              │
│  - proprietary_code                                              │
│  - proprietary_issuer                                           │
│  - description                                                   │
│  - is_credit                                                     │
│  - is_debit                                                      │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                 PAYMENT_INSTRUCTION                              │
│  - instruction_id (internal)                                    │
│  - message_id                                                    │
│  - payment_info_id                                              │
│  - end_to_end_id                                                │
│  - uetr                                                          │
│  - instruction_status                                           │
│  - debtor (Party)                                               │
│  - debtor_account                                               │
│  - debtor_agent (FinancialInstitution)                         │
│  - creditor (Party)                                             │
│  - creditor_account                                             │
│  - creditor_agent (FinancialInstitution)                       │
│  - amount                                                        │
│  - currency                                                      │
│  - requested_execution_date                                     │
│  - purpose                                                       │
│  - category_purpose                                             │
│  - remittance_information                                       │
│  - charges_bearer                                               │
└─────────────────────────────────────────────────────────────────┘
```

### Reference Data Entities

```
┌────────────────────────────────────────┐
│           CURRENCY                      │
│  - iso_code (ISO 4217)                 │
│  - name                                 │
│  - decimal_places                       │
│  - is_active                           │
└────────────────────────────────────────┘

┌────────────────────────────────────────┐
│           COUNTRY                       │
│  - iso_code (ISO 3166-1 alpha-2)       │
│  - name                                 │
│  - is_sepa_member                      │
│  - is_active                           │
└────────────────────────────────────────┘

┌────────────────────────────────────────┐
│        PURPOSE_CODE                     │
│  - code                                 │
│  - name                                 │
│  - description                         │
│  - is_category_purpose                 │
│  - is_active                           │
└────────────────────────────────────────┘

┌────────────────────────────────────────┐
│      RETURN_REASON_CODE                 │
│  - code                                 │
│  - name                                 │
│  - description                         │
│  - is_active                           │
└────────────────────────────────────────┘

┌────────────────────────────────────────┐
│      STATUS_REASON_CODE                 │
│  - code                                 │
│  - name                                 │
│  - description                         │
│  - applies_to_message_types[]          │
│  - is_active                           │
└────────────────────────────────────────┘
```

---

## Patterns Identified

### 1. Message Envelope Pattern

All ISO 20022 messages follow a consistent envelope structure:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<Document xmlns="urn:iso:std:iso:20022:tech:xsd:{message_id}">
  <{MessageRootElement}>
    <GrpHdr>
      <MsgId>{unique_message_id}</MsgId>
      <CreDtTm>{ISO_8601_datetime}</CreDtTm>
      <!-- Message-specific header elements -->
    </GrpHdr>
    <!-- Message-specific body elements -->
  </{MessageRootElement}>
</Document>
```

### 2. Party Identification Pattern

Parties are identified using a choice of identifiers:

```yaml
party_identification:
  name: string                    # Always present
  identification:                 # Choice of:
    organisation_id:              # For legal entities
      - bic: string
      - lei: string
      - other: scheme + id
    OR
    private_id:                   # For individuals
      - date_place_birth: date + location
      - other: scheme + id (passport, driver license, etc.)
```

### 3. Account Identification Pattern

Accounts use IBAN where available, with fallback to proprietary schemes:

```yaml
account_identification:
  iban: string                    # Preferred for SEPA/EU
  OR
  other:
    id: string                    # Account number
    scheme_name:
      code: string                # BBAN, proprietary scheme code
    issuer: string                # Optional issuer
```

### 4. Amount with Currency Pattern

All monetary amounts include currency:

```yaml
amount:
  value: decimal                  # Positive number
  currency: string                # ISO 4217 code
credit_debit_indicator: enum      # CRDT or DBIT
```

### 5. Date/DateTime Pattern

Dates can be represented as date-only or full datetime:

```yaml
date_choice:
  date: date                      # YYYY-MM-DD
  OR
  date_time: datetime             # ISO 8601 with timezone
```

### 6. Code or Proprietary Pattern

Many code fields allow standard or proprietary values:

```yaml
code_or_proprietary:
  code: string                    # Standard external code
  OR
  proprietary: string             # Bank/institution-specific
```

### 7. Pagination Pattern

Large messages support pagination:

```yaml
pagination:
  page_number: string             # Current page
  last_page_indicator: boolean    # True if last page
```

### 8. Supplementary Data Pattern

Messages can include extension data:

```yaml
supplementary_data:
  place_and_name: string          # XPath-like location
  envelope: any                   # XML any element for extensions
```

---

## Sample YAML Configurations

### Bank Transaction Code Mapping Configuration

```yaml
# bank_transaction_codes.yaml
transaction_code_mappings:
  # Credit Transfers Received
  - domain: PMNT
    family: RCDT
    sub_families:
      - code: DMCT
        description: "Domestic Credit Transfer Received"
        internal_type: CREDIT_TRANSFER_DOMESTIC
        is_credit: true

      - code: XBCT
        description: "Cross-Border Credit Transfer Received"
        internal_type: CREDIT_TRANSFER_INTERNATIONAL
        is_credit: true

      - code: ESCT
        description: "SEPA Credit Transfer Received"
        internal_type: CREDIT_TRANSFER_SEPA
        is_credit: true

      - code: INST
        description: "Instant Credit Transfer Received"
        internal_type: CREDIT_TRANSFER_INSTANT
        is_credit: true

      - code: STDO
        description: "Standing Order Credit"
        internal_type: STANDING_ORDER_CREDIT
        is_credit: true

  # Credit Transfers Issued
  - domain: PMNT
    family: ICDT
    sub_families:
      - code: DMCT
        description: "Domestic Credit Transfer Issued"
        internal_type: CREDIT_TRANSFER_DOMESTIC
        is_credit: false

      - code: XBCT
        description: "Cross-Border Credit Transfer Issued"
        internal_type: CREDIT_TRANSFER_INTERNATIONAL
        is_credit: false

      - code: ESCT
        description: "SEPA Credit Transfer Issued"
        internal_type: CREDIT_TRANSFER_SEPA
        is_credit: false

      - code: SALA
        description: "Salary Payment"
        internal_type: SALARY_PAYMENT
        is_credit: false
        category_purpose: SALA

  # Direct Debits
  - domain: PMNT
    family: RDDT
    sub_families:
      - code: ESDD
        description: "SEPA Direct Debit Received"
        internal_type: DIRECT_DEBIT_SEPA
        is_credit: false

  - domain: PMNT
    family: IDDT
    sub_families:
      - code: ESDD
        description: "SEPA Direct Debit Collection"
        internal_type: DIRECT_DEBIT_COLLECTION
        is_credit: true

  # Miscellaneous Operations
  - domain: PMNT
    family: MCOP
    sub_families:
      - code: INTR
        description: "Interest Credit"
        internal_type: INTEREST_CREDIT
        is_credit: true

      - code: FEES
        description: "Fee Reversal"
        internal_type: FEE_REVERSAL
        is_credit: true

  - domain: PMNT
    family: MDOP
    sub_families:
      - code: FEES
        description: "Bank Fees"
        internal_type: BANK_FEE
        is_credit: false

      - code: INTR
        description: "Interest Debit"
        internal_type: INTEREST_DEBIT
        is_credit: false

  # Account Management
  - domain: ACMT
    family: MCOP
    sub_families:
      - code: INTR
        description: "Account Interest Credit"
        internal_type: ACCOUNT_INTEREST_CREDIT
        is_credit: true

      - code: OTHR
        description: "Account Adjustment Credit"
        internal_type: ACCOUNT_ADJUSTMENT_CREDIT
        is_credit: true
```

### Purpose Code Configuration

```yaml
# purpose_codes.yaml
category_purposes:
  - code: SALA
    name: "Salary Payment"
    description: "Payment of salaries"
    applicable_to:
      - pain.001
      - pacs.008

  - code: PENS
    name: "Pension Payment"
    description: "Payment of pension"
    applicable_to:
      - pain.001
      - pacs.008

  - code: SUPP
    name: "Supplier Payment"
    description: "Payment to supplier"
    applicable_to:
      - pain.001
      - pacs.008

  - code: TAXS
    name: "Tax Payment"
    description: "Payment of taxes"
    applicable_to:
      - pain.001
      - pacs.008

  - code: DIVI
    name: "Dividend"
    description: "Payment of dividends"
    applicable_to:
      - pain.001
      - pacs.008

  - code: INTC
    name: "Intra Company"
    description: "Intra company payments"
    applicable_to:
      - pain.001
      - pacs.008

purpose_codes:
  trade:
    - code: GDDS
      name: "Goods"
      description: "Purchase and sale of goods"
    - code: SCVE
      name: "Services"
      description: "Purchase and sale of services"

  financial:
    - code: INTC
      name: "Interest"
      description: "Interest payment"
    - code: DIVD
      name: "Dividend"
      description: "Dividend payment"
    - code: INSU
      name: "Insurance"
      description: "Insurance premium"

  payroll:
    - code: SALA
      name: "Salary"
      description: "Salary payment"
    - code: PENS
      name: "Pension"
      description: "Pension payment"
    - code: SSBE
      name: "Social Security"
      description: "Social security benefit"

  tax:
    - code: TAXS
      name: "Tax"
      description: "Tax payment"
    - code: ESTX
      name: "Estate Tax"
      description: "Estate tax payment"
    - code: VATX
      name: "VAT"
      description: "VAT payment"
```

### Balance Type Configuration

```yaml
# balance_types.yaml
balance_types:
  booked:
    - code: OPBD
      name: "Opening Booked"
      description: "Book balance at beginning of reporting period"
      mandatory_in:
        - camt.053
      optional_in:
        - camt.052

    - code: CLBD
      name: "Closing Booked"
      description: "Book balance at end of reporting period"
      mandatory_in:
        - camt.053
      optional_in:
        - camt.052

    - code: ITBD
      name: "Interim Booked"
      description: "Running booked balance during business day"
      optional_in:
        - camt.052

    - code: PRCD
      name: "Previously Closed"
      description: "Balance at previous close"
      optional_in:
        - camt.052
        - camt.053

  available:
    - code: OPAV
      name: "Opening Available"
      description: "Available balance at period start"
      optional_in:
        - camt.052
        - camt.053

    - code: CLAV
      name: "Closing Available"
      description: "Available balance at period end"
      optional_in:
        - camt.052
        - camt.053

    - code: ITAV
      name: "Interim Available"
      description: "Available balance during business day"
      optional_in:
        - camt.052

    - code: FWAV
      name: "Forward Available"
      description: "Projected available balance"
      optional_in:
        - camt.052
        - camt.053

  informational:
    - code: INFO
      name: "Information"
      description: "Informational balance only"
      optional_in:
        - camt.052
        - camt.053

    - code: XPCD
      name: "Expected"
      description: "Expected/projected balance"
      optional_in:
        - camt.052
        - camt.053
```

### Message Import Configuration

```yaml
# camt_import_config.yaml
camt_import:
  supported_versions:
    camt.052:
      - "camt.052.001.02"
      - "camt.052.001.08"
      - "camt.052.001.13"
    camt.053:
      - "camt.053.001.02"
      - "camt.053.001.08"
      - "camt.053.001.13"
    camt.054:
      - "camt.054.001.02"
      - "camt.054.001.08"
      - "camt.054.001.13"

  namespace_mappings:
    "urn:iso:std:iso:20022:tech:xsd:camt.052.001.02": camt.052.v02
    "urn:iso:std:iso:20022:tech:xsd:camt.052.001.08": camt.052.v08
    "urn:iso:std:iso:20022:tech:xsd:camt.052.001.13": camt.052.v13
    "urn:iso:std:iso:20022:tech:xsd:camt.053.001.02": camt.053.v02
    "urn:iso:std:iso:20022:tech:xsd:camt.053.001.08": camt.053.v08
    "urn:iso:std:iso:20022:tech:xsd:camt.053.001.13": camt.053.v13

  field_mappings:
    statement:
      id: "/Stmt/Id"
      electronic_sequence_number: "/Stmt/ElctrncSeqNb"
      legal_sequence_number: "/Stmt/LglSeqNb"
      creation_datetime: "/Stmt/CreDtTm"
      from_to_datetime: "/Stmt/FrToDt"
      account_iban: "/Stmt/Acct/Id/IBAN"
      account_other: "/Stmt/Acct/Id/Othr/Id"
      account_currency: "/Stmt/Acct/Ccy"
      account_name: "/Stmt/Acct/Nm"
      account_owner_name: "/Stmt/Acct/Ownr/Nm"

    balance:
      type_code: "/Bal/Tp/CdOrPrtry/Cd"
      amount: "/Bal/Amt"
      currency: "/Bal/Amt/@Ccy"
      credit_debit_indicator: "/Bal/CdtDbtInd"
      date: "/Bal/Dt/Dt"
      datetime: "/Bal/Dt/DtTm"

    entry:
      reference: "/Ntry/NtryRef"
      amount: "/Ntry/Amt"
      currency: "/Ntry/Amt/@Ccy"
      credit_debit_indicator: "/Ntry/CdtDbtInd"
      reversal_indicator: "/Ntry/RvslInd"
      status: "/Ntry/Sts/Cd"
      booking_date: "/Ntry/BookgDt/Dt"
      booking_datetime: "/Ntry/BookgDt/DtTm"
      value_date: "/Ntry/ValDt/Dt"
      value_datetime: "/Ntry/ValDt/DtTm"
      account_servicer_reference: "/Ntry/AcctSvcrRef"
      bank_tx_domain: "/Ntry/BkTxCd/Domn/Cd"
      bank_tx_family: "/Ntry/BkTxCd/Domn/Fmly/Cd"
      bank_tx_subfamily: "/Ntry/BkTxCd/Domn/Fmly/SubFmlyCd"
      bank_tx_proprietary: "/Ntry/BkTxCd/Prtry/Cd"

    transaction:
      message_id: "/TxDtls/Refs/MsgId"
      account_servicer_reference: "/TxDtls/Refs/AcctSvcrRef"
      payment_info_id: "/TxDtls/Refs/PmtInfId"
      instruction_id: "/TxDtls/Refs/InstrId"
      end_to_end_id: "/TxDtls/Refs/EndToEndId"
      transaction_id: "/TxDtls/Refs/TxId"
      mandate_id: "/TxDtls/Refs/MndtId"
      debtor_name: "/TxDtls/RltdPties/Dbtr/Nm"
      debtor_iban: "/TxDtls/RltdPties/DbtrAcct/Id/IBAN"
      creditor_name: "/TxDtls/RltdPties/Cdtr/Nm"
      creditor_iban: "/TxDtls/RltdPties/CdtrAcct/Id/IBAN"
      remittance_unstructured: "/TxDtls/RmtInf/Ustrd"
      remittance_creditor_reference: "/TxDtls/RmtInf/Strd/CdtrRefInf/Ref"

  validation_rules:
    - field: statement.id
      required: true
      max_length: 35

    - field: entry.amount
      required: true
      min_value: 0

    - field: entry.credit_debit_indicator
      required: true
      allowed_values: ["CRDT", "DBIT"]

    - field: entry.status
      required: true
      allowed_values: ["BOOK", "PDNG", "INFO", "FUTR"]

    - field: balance.type_code
      required: true
      allowed_values: ["OPBD", "CLBD", "ITBD", "PRCD", "OPAV", "CLAV", "ITAV", "FWAV", "INFO", "XPCD"]
```

### Payment Export Configuration

```yaml
# pain_export_config.yaml
pain_export:
  default_version: "pain.001.001.09"

  supported_versions:
    - "pain.001.001.03"   # Widely supported legacy
    - "pain.001.001.09"   # Current recommended

  message_structure:
    group_header:
      message_id:
        format: "{date}_{sequence}_{originator}"
        max_length: 35
      creation_datetime:
        format: "ISO8601"
      number_of_transactions:
        type: "count"
      control_sum:
        type: "sum_of_amounts"
      initiating_party:
        source: "company_profile"

    payment_information:
      payment_info_id:
        format: "{batch_id}"
        max_length: 35
      payment_method:
        default: "TRF"
        allowed: ["TRF", "CHK"]
      batch_booking:
        default: true
      requested_execution_date:
        source: "instruction.execution_date"
      debtor:
        source: "account.owner"
      debtor_account:
        source: "account.iban"
      debtor_agent:
        source: "account.servicer_bic"

    credit_transfer_transaction:
      payment_id:
        instruction_id:
          format: "{internal_ref}"
        end_to_end_id:
          format: "{customer_ref}"
      amount:
        source: "instruction.amount"
        currency_attribute: true
      creditor_agent:
        source: "instruction.creditor_bank_bic"
      creditor:
        source: "instruction.creditor"
      creditor_account:
        source: "instruction.creditor_iban"
      purpose:
        source: "instruction.purpose_code"
      remittance_information:
        unstructured:
          max_length: 140
          source: "instruction.payment_reference"
        structured:
          creditor_reference:
            source: "instruction.structured_reference"

  sepa_specific:
    service_level:
      code: "SEPA"
    local_instrument:
      code: "CORE"
    charge_bearer: "SLEV"

  cross_border_specific:
    charge_bearer:
      options: ["DEBT", "CRED", "SHAR"]
      default: "SHAR"
    intermediary_agents:
      max_count: 3
```

---

## Integration Points

### Import Interfaces

#### CAMT Import Service

```yaml
camt_import_service:
  endpoints:
    - type: file_upload
      formats: [xml]
      validation: xsd

    - type: sftp_pull
      schedule: "*/15 * * * *"  # Every 15 minutes
      directory: "/incoming/statements"

    - type: api_push
      method: POST
      path: "/api/v1/statements/import"
      content_type: "application/xml"

  processing:
    steps:
      1_validate:
        - xml_well_formed
        - xsd_validation
        - business_rules

      2_parse:
        - extract_header
        - extract_balances
        - extract_entries
        - extract_transactions

      3_transform:
        - map_transaction_codes
        - normalize_parties
        - convert_amounts

      4_store:
        - upsert_statement
        - upsert_entries
        - update_balances

      5_notify:
        - webhook_callbacks
        - event_publish

  error_handling:
    validation_errors:
      action: reject
      notification: email

    duplicate_statement:
      action: skip
      notification: log

    processing_error:
      action: retry
      max_retries: 3
      backoff: exponential
```

#### MT940 to CAMT Migration Mapping

```yaml
mt940_to_camt_mapping:
  header:
    mt940_20: camt_stmt_id
    mt940_25: camt_acct_id
    mt940_28: camt_seq_nb

  balance_60:
    D/C: camt_cdt_dbt_ind
    Date: camt_bal_dt
    Currency: camt_bal_ccy
    Amount: camt_bal_amt
    Type: OPBD

  balance_62:
    D/C: camt_cdt_dbt_ind
    Date: camt_bal_dt
    Currency: camt_bal_ccy
    Amount: camt_bal_amt
    Type: CLBD

  transaction_61:
    Value_Date: camt_val_dt
    Entry_Date: camt_bookg_dt
    D/C: camt_cdt_dbt_ind
    Amount: camt_amt
    Swift_Code: camt_bk_tx_cd  # Requires code mapping
    Reference: camt_ntry_ref

  transaction_86:
    Text: camt_rmt_inf_ustrd
```

### Export Interfaces

#### PAIN Export Service

```yaml
pain_export_service:
  endpoints:
    - type: file_download
      formats: [xml]
      path: "/api/v1/payments/export"

    - type: sftp_push
      directory: "/outgoing/payments"

    - type: bank_api
      protocol: ebics
      order_type: "CCT"  # SEPA Credit Transfer

  payment_types:
    sepa_credit_transfer:
      message: pain.001
      service_level: SEPA
      local_instrument: CORE

    sepa_instant:
      message: pain.001
      service_level: SEPA
      local_instrument: INST

    cross_border:
      message: pain.001
      service_level: null
      intermediary_agents: true

    direct_debit:
      message: pain.008
      service_level: SEPA
      local_instrument: CORE

  batching:
    by_execution_date: true
    by_debtor_account: true
    max_transactions: 100000

  signing:
    format: xmldsig
    algorithm: RSA-SHA256
    certificate: bank_certificate
```

### Reconciliation Interface

```yaml
reconciliation_service:
  matching_rules:
    - name: end_to_end_id_match
      priority: 1
      fields:
        - statement.entry.transaction.end_to_end_id
        - payment.instruction.end_to_end_id
      match_type: exact

    - name: amount_reference_match
      priority: 2
      fields:
        - statement.entry.amount
        - statement.entry.transaction.creditor_reference
        - invoice.amount
        - invoice.reference
      match_type: exact

    - name: fuzzy_match
      priority: 3
      fields:
        - statement.entry.amount
        - statement.entry.value_date
        - statement.entry.transaction.remittance_info
      match_type: fuzzy
      threshold: 0.85

  unmatched_handling:
    create_suspense_entry: true
    notification: workflow
    aging_days: 30
```

---

## Sources and References

### Official ISO 20022 Resources
- [ISO 20022 Message Definitions](https://www.iso20022.org/iso-20022-message-definitions) - Official message catalog
- [ISO 20022 External Code Sets](https://www.iso20022.org/catalogue-messages/additional-content-messages/external-code-sets) - Current code lists
- [ISO 20022 Data Dictionary](https://www.iso20022.org/understanding-data-dictionary) - Business component definitions
- [ISO 20022 Financial Repository](https://www.iso20022.org/financial-repository) - Complete data dictionary

### Bank Implementation Guides
- [J.P. Morgan ISO 20022 Migration Guide](https://www.jpmorgan.com/insights/payments/fx-cross-border/iso-20022-migration) - Migration guidance and FAQs
- [Deutsche Bank ISO 20022 Transition Guide](https://corporates.db.com/in-focus/Focus-topics/iso20022/blogs/transitioning-to-iso-20022-account-statements) - camt.053 transition
- [Bank of America camt.053 Reference Guide](https://images.em.bankofamerica.com/GTS/ISO_20022/ReferenceGuideBanktoCustomerStatement(CAMT.053).pdf) - Detailed field mappings
- [Goldman Sachs camt Developer Guide](https://developer.gs.com/docs/services/transaction-banking/camt-intro/) - Sample files and structure

### Industry Standards
- [BIS/CPMI Harmonized ISO 20022 Data Requirements](https://www.bis.org/cpmi/publ/d218.pdf) - Cross-border payment requirements
- [SWIFT CBPR+ Guidelines](https://www.swift.com/standards/iso-20022/iso-20022-financial-institutions-focus-payments-instructions) - Cross-border payment guidelines
- [European Payments Council SEPA Guidelines](https://www.europeanpaymentscouncil.eu/what-we-do/epc-payment-schemes/sepa-credit-transfer/sepa-credit-transfer-rulebook-and) - SEPA implementation

### Technical Specifications
- [SEPA for Corporates Practical Guide](https://www.sepaforcorporates.com/swift-for-corporates/a-practical-guide-to-the-bank-statement-camt-053-format/) - camt.053 practical examples
- [Finnish Banking Association ISO 20022 Guide](https://www.finanssiala.fi/wp-content/uploads/2021/03/ISO-20022-Account-Statement-Guide-2020.pdf) - Balance and entry details
- [Swiss Implementation Guidelines](https://www.six-group.com/dam/download/banking-services/interbank-clearing/en/standardization/iso/swiss-recommendations/archives/implementation-guidelines-cm/implementation-guidelines-camt_v1_6_181217.pdf) - Comprehensive CAMT guide

### Message Structure References
- [PACS Messages Deep Dive](https://contact-rajeshvinayagam.medium.com/a-deep-dive-into-pacs-messages-in-iso-20022-549cf04a1360) - pacs.008, pacs.002, pacs.004
- [PAIN Messages Guide](https://www.cashbook.com/understanding-iso-20022-and-pain-messages-a-complete-guide/) - pain.001, pain.002
- [Bank Transaction Codes Structure](https://danskeci.com/-/media/pdf/danskeci-com/iso-20022-xml/banktransactioncode_appendix.pdf) - Domain/Family/Subfamily codes

---

## Open Questions

### Implementation Decisions Required

1. **Version Support Strategy**
   - Should we support multiple XSD versions simultaneously?
   - How to handle version-specific field differences?
   - Strategy for deprecated field handling during transition?

2. **Proprietary Code Handling**
   - How to map bank-specific proprietary transaction codes to standard BTCs?
   - Should we maintain a configurable mapping table per bank?
   - How to handle unmapped proprietary codes?

3. **Multi-Bank Support**
   - Different banks may use different camt versions
   - Statement formats may vary (pagination, batch handling)
   - How to normalize data from multiple sources?

4. **Remittance Information Parsing**
   - Legacy unstructured remittance often contains semi-structured data
   - Should we attempt to parse patterns from unstructured text?
   - How to handle mixed structured/unstructured in same statement?

5. **Real-Time vs Batch Processing**
   - camt.054 notifications require real-time processing
   - camt.053 statements are typically batch/end-of-day
   - How to unify processing model for different message types?

6. **Duplicate Detection**
   - What constitutes a duplicate entry/transaction?
   - Use message ID, account servicer reference, or combination?
   - How to handle legitimate corrections/amendments?

7. **Currency Handling**
   - Multi-currency accounts with entries in different currencies
   - FX conversion tracking and reporting
   - Base currency normalization for analytics

8. **Regulatory Reporting**
   - Which regulatory reporting elements to capture and store?
   - Country-specific requirements (UK, EU, US, etc.)?
   - How to support changing regulatory requirements?

### Technical Questions

9. **XML Processing Performance**
   - Large camt.053 files with thousands of entries
   - Streaming vs DOM parsing tradeoffs
   - Memory management for batch processing

10. **Schema Validation**
    - Strict XSD validation vs lenient parsing?
    - How to handle non-compliant bank files?
    - Validation error reporting and correction workflow

11. **Timezone Handling**
    - Booking dates without times vs full datetime
    - Cross-timezone transaction matching
    - Value date calculations across timezones

12. **Archive and Audit**
    - Original XML storage requirements
    - Audit trail for parsed data
    - Data retention policies per jurisdiction
