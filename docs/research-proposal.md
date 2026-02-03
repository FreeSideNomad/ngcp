# Research Proposal: Configuration-Driven Core Banking Platform

## Executive Summary

This research aims to design a **next-generation core banking platform** based on **knowledge-level modeling** principles from Martin Fowler's "Analysis Patterns". The platform will be configuration-driven, enabling banks to define and modify financial products through metadata rather than code changes.

## Research Objectives

### Primary Goal
Design a comprehensive, language-agnostic architecture for a core banking platform capable of servicing diverse financial products through configuration rather than custom development.

### Scope of Financial Products

| Category | Products |
|----------|----------|
| **Deposit Accounts** | Chequing, savings, fixed-term deposits |
| **Credit Products** | Term loans, mortgages, credit cards, buy-now-pay-later |
| **Liquidity Management** | Sweeps, notional balance pooling, virtual account management |
| **Fees & Billing** | Activity fees, recurring fees, consolidated billing |
| **Pricing** | Product pricing, product bundling |
| **Investment** | Portfolio accounting |

---

## Part 1: Foundational Patterns from Analysis Patterns

### 1.1 Knowledge-Level Modeling

The core architectural principle separates:

- **Operational Level**: Actual account instances, transactions, balances
- **Knowledge Level**: Rules, configurations, and product definitions that govern operational behavior

This separation enables:
- Product definition without code changes
- Runtime product modification
- Multi-tenant product variations
- Product lifecycle management (versioning, deprecation)

### 1.2 Accounting Patterns (Chapter 6)

Key patterns to implement:

| Pattern | Description | Application |
|---------|-------------|-------------|
| **Account** | Container accumulating transaction effects | All financial products |
| **Transaction/Entry** | Records of value changes | Debits, credits, adjustments |
| **Posting Rules** | Knowledge-level rules creating entries from events | Interest accrual, fee charging |
| **Summary Account** | Aggregates balances from detail accounts | Customer portfolio view |
| **Memo Account** | Tracks non-monetary quantities | Points, units, limits |
| **Posting Rule Execution** | Eager, account-based, or backward-chained firing | Event-driven processing |

### 1.3 Additional Relevant Patterns

- **Party** (Chapter 2): Customer and institutional entity modeling
- **Accountability** (Chapter 2): Relationships between parties
- **Quantity & Measurement** (Chapter 3): Multi-currency, unit handling
- **Planning** (Chapter 8): Scheduled actions, resource allocation
- **Trading & Contracts** (Chapter 9-10): Complex financial instruments

---

## Part 2: Reference Implementation Analysis

### 2.1 FreeSideNomad/transaction-accounts (Python)

**Architecture Highlights:**
- Configuration-driven account type definitions
- **Position Types**: Multiple balance buckets per account (e.g., principal, accrued interest, withholding tax)
- **Transaction Types**: Defined operations with debit/credit rules
- **Schedules**: Automated triggers at specified frequencies (daily, monthly)
- **Rates**: Tiered interest calculations based on balance thresholds
- **AccountValuation**: Processes events and executes scheduled operations

**Key Insights:**
- Custom expressions access account state without hardcoding
- Derived transactions auto-generated (e.g., tax from interest capitalization)
- Supports year-long forecasting/projection

### 2.2 igormusich/transactrules-accounts (Java/TypeScript)

**Architecture Highlights:**
- Full-stack Java backend with Spring framework
- TypeScript frontend for account management
- Kubernetes-native deployment
- Environment-based configuration management

**Key Insights:**
- Enterprise deployment patterns
- CI/CD integration with Jenkins
- Multi-environment support (local, Minikube, GKE)

---

## Part 3: Industry Standards and Frameworks

### 3.1 BIAN (Banking Industry Architecture Network)

BIAN provides a semantic framework for banking services with:
- **Service Domains**: Modular business capabilities (customer management, payments, risk)
- **Service-Oriented Architecture**: Discrete, reusable services
- **ISO 20022 Alignment**: Global financial messaging interoperability
- **Coreless Banking Initiative**: API-based microservices architecture

**Research Tasks:**
- [ ] Map BIAN service domains to platform capabilities
- [ ] Align data models with BIAN semantic definitions
- [ ] Define API specifications following BIAN patterns

### 3.2 ISO 20022 Standards

Key message types for account management:

| Message | Purpose |
|---------|---------|
| **camt.052** | Intraday account report |
| **camt.053** | End-of-day bank statement |
| **camt.054** | Debit/credit notifications |
| **camt.060** | Account reporting request |

**Research Tasks:**
- [ ] Design internal models compatible with ISO 20022 export
- [ ] Define transaction code mappings
- [ ] Support multi-currency and cross-border requirements

### 3.3 Open Source Core Banking Systems

#### Apache Fineract
- Cloud-ready, headless core banking
- Open APIs for integration
- Client data, loan/savings portfolio, accounting, reporting
- **Note**: Microservice version (Fineract CN) deprecated in 2023

#### Open Bank Project
- Open Banking API standards compliance
- UK Open Banking, Berlin Group, PSD2

**Research Tasks:**
- [ ] Analyze Apache Fineract domain model
- [ ] Evaluate integration patterns with Open Banking APIs

---

## Part 4: Modern Architectural Patterns

### 4.1 Commercial Reference: Thought Machine Vault Core

**Universal Product Engine:**
- Smart contracts define financial product logic
- Hooks execute at account lifecycle events
- Parameter-driven configuration
- Supports: Transaction accounts, savings, loans, mortgages, credit cards, Islamic banking, BNPL, wallets

**Key Design Principles:**
- Developer-friendly code for product definition
- Contracts API for standardized function exposure
- Highly configurable custom products
- Back-book migration capability

### 4.2 Architectural Patterns for Consideration

| Pattern | Application |
|---------|-------------|
| **Domain-Driven Design (DDD)** | Bounded contexts per financial domain |
| **Event-Driven Architecture** | Real-time processing, audit trails |
| **Saga Pattern** | Distributed transaction management |
| **CQRS** | Separate read/write models for performance |
| **Event Sourcing** | Complete audit history, point-in-time reconstruction |

### 4.3 Virtual Account Management Architecture

**Key Concepts:**
- Virtual accounts as sub-ledger linked to physical accounts
- No direct fund holding - tracking and reconciliation only
- 30-40% reduction in banking costs vs. physical accounts
- Integration with notional pooling and sweeps

---

## Part 5: Research Questions

### Core Architecture

1. How should the knowledge-level be structured for maximum flexibility?
2. What is the optimal granularity for posting rules?
3. How to handle product versioning and backward compatibility?
4. What execution model for posting rules (eager vs. lazy evaluation)?

### Product Configuration

5. What primitives are needed for a universal product configuration language?
6. How to express complex conditions and calculations?
7. How to validate product configurations before deployment?
8. How to support product bundling and cross-product dependencies?

### Liquidity Management

9. What data structures support efficient sweep operations?
10. How to model notional vs. physical pooling in the same framework?
11. How to handle cross-currency and cross-border pooling?

### Integration & Standards

12. How to ensure ISO 20022 compatibility in the core model?
13. What Open Banking APIs should be native to the platform?
14. How to support regulatory reporting requirements?

### Technology Selection (Later Phase)

15. What criteria for implementation language selection?
16. Database technology (relational vs. event store vs. hybrid)?
17. Deployment model (cloud-native, multi-tenant, on-premise)?

---

## Part 6: Research Methodology

### Phase 1: Literature Review
- Complete analysis of Martin Fowler's Analysis Patterns chapters 6-7
- Review BIAN framework documentation
- Study ISO 20022 message specifications
- Analyze academic papers on banking system architecture

### Phase 2: Reference Implementation Deep-Dive
- Code analysis of transaction-accounts and transactrules-accounts
- Document patterns and anti-patterns found
- Extract reusable design elements

### Phase 3: Industry Analysis
- Survey commercial core banking platforms (Thought Machine, Temenos, Finacle)
- Identify common patterns across implementations
- Document vendor-specific innovations

### Phase 4: Domain Modeling
- Define core domain entities and relationships
- Create knowledge-level metamodel
- Design posting rule specification language
- Model liquidity management constructs

### Phase 5: Architecture Design
- Define system architecture and component boundaries
- Specify APIs and integration patterns
- Design event model and processing flows
- Document deployment and scaling considerations

### Phase 6: Validation
- Prototype key mechanisms
- Test product configuration scenarios
- Validate against regulatory requirements

---

## Part 7: Deliverables

1. **Domain Model Documentation**
   - Entity diagrams with knowledge/operational level separation
   - Posting rule specification format
   - Product configuration schema

2. **Architecture Decision Records (ADRs)**
   - Key architectural decisions with rationale
   - Trade-off analysis for major choices

3. **Reference Designs**
   - Sample product configurations (savings, loan, credit card)
   - Liquidity management scenarios
   - Fee and billing examples

4. **Standards Mapping**
   - BIAN service domain alignment
   - ISO 20022 data model mappings

5. **Technology Evaluation Criteria**
   - Language selection matrix
   - Database technology comparison
   - Deployment platform requirements

---

## References

### Books
- Fowler, M. (1996). *Analysis Patterns: Reusable Object Models*. Addison-Wesley.
- Evans, E. (2003). *Domain-Driven Design*. Addison-Wesley.

### Industry Standards
- [BIAN Framework](https://bian.org/)
- [ISO 20022](https://www.iso20022.org/)
- [Apache Fineract](https://fineract.apache.org/)
- [Open Bank Project](https://www.openbankproject.com/)

### Reference Implementations
- [FreeSideNomad/transaction-accounts](https://github.com/FreeSideNomad/transaction-accounts)
- [igormusich/transactrules-accounts](https://github.com/igormusich/transactrules-accounts)

### Commercial Systems
- [Thought Machine Vault Core](https://www.thoughtmachine.net/vault-core)
- [Infosys Finacle](https://www.finacle.com/)
- [Temenos Transact](https://www.temenos.com/)

### Articles
- [Infosys: Four Design Patterns to Innovate Around a Bank's Core](https://www.infosys.com/iki/perspectives/four-design-patterns.html)
- [Knowis: Domain-Driven Design in Banking](https://www.knowis.com/blog/domain-driven-design-structured-modeling-of-complex-software-systems-in-banking)
- [Thought Machine: Building a Core Banking System in a Distributed Environment](https://www.thoughtmachine.net/blog/building-a-core-banking-system-in-a-distributed-environment)
- [J.P. Morgan: Virtual Account Management Considerations](https://www.jpmorgan.com/insights/treasury/liquidity-management/virtual-account-management)
