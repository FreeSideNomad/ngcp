# Research Plan: Configuration-Driven Core Banking Platform

## Overview

This plan breaks the research into **10 parallel tasks**, each producing detailed findings in `docs/research/{topic}.md`. All findings will be synthesized into `docs/research-final.md` with a comprehensive domain model design expressed in YAML documents following [eng-schemas](https://github.com/FreeSideNomad/eng-schemas).

## Research Structure

```
docs/
├── research-plan.md          # This file
├── research-final.md         # Unified synthesis document
└── research/
    ├── 01-analysis-patterns.md
    ├── 02-reference-implementations.md
    ├── 03-bian-framework.md
    ├── 04-iso20022-messaging.md
    ├── 05-deposit-products.md
    ├── 06-credit-products.md
    ├── 07-liquidity-management.md
    ├── 08-fees-billing-pricing.md
    ├── 09-investment-portfolio.md
    └── 10-technology-evaluation.md
```

---

## Task 1: Analysis Patterns Foundation

**File**: `docs/research/01-analysis-patterns.md`

### Objectives
- Deep analysis of Martin Fowler's Analysis Patterns (Chapters 6-7)
- Extract and document accounting model patterns
- Define knowledge-level vs operational-level separation
- Map posting rules, execution strategies, and entry patterns

### Research Questions
1. How do Account, Transaction, and Entry patterns relate?
2. What are the different posting rule execution strategies (eager, account-based, backward-chained)?
3. How does the knowledge level separate product configuration from runtime?
4. What patterns support multi-currency and multi-ledger scenarios?

### Deliverables
- Pattern catalog with diagrams
- Knowledge-level metamodel definition
- Posting rule specification language concepts
- Mapping to DDD tactical patterns

### Sources
- Analysis Patterns book (source/analysis-patterns.md) - Chapters 6, 7
- Martin Fowler's website articles on analysis patterns

---

## Task 2: Reference Implementation Analysis

**File**: `docs/research/02-reference-implementations.md`

### Objectives
- Deep code analysis of FreeSideNomad/transaction-accounts
- Deep code analysis of igormusich/transactrules-accounts
- Extract design patterns and configuration structures
- Document strengths, limitations, and lessons learned

### Research Questions
1. How do position types model multiple balance buckets?
2. How are posting rules/transaction types configured?
3. What schedule/calendar abstractions exist?
4. How are tiered rates and calculations expressed?
5. What event-driven patterns are used?

### Deliverables
- Architecture comparison matrix
- Configuration schema analysis
- Code pattern extraction
- Gap analysis for missing capabilities

### Sources
- https://github.com/FreeSideNomad/transaction-accounts
- https://github.com/igormusich/transactrules-accounts

---

## Task 3: BIAN Framework and Service Domains

**File**: `docs/research/03-bian-framework.md`

### Objectives
- Map BIAN service domains to core banking capabilities
- Understand BIAN's semantic framework and service catalog
- Extract relevant service domain definitions
- Align with coreless banking architecture principles

### Research Questions
1. Which BIAN service domains cover deposit, lending, and payments?
2. How does BIAN model product configuration and lifecycle?
3. What are BIAN's context mapping patterns?
4. How does BIAN integrate with ISO 20022?

### Deliverables
- Service domain mapping to platform capabilities
- BIAN vocabulary alignment
- API pattern recommendations
- Integration architecture guidelines

### Sources
- https://bian.org/
- BIAN Service Landscape documentation
- BIAN coreless banking materials

---

## Task 4: ISO 20022 and Financial Messaging

**File**: `docs/research/04-iso20022-messaging.md`

### Objectives
- Document relevant ISO 20022 message types
- Extract data model patterns from CAMT messages
- Define internal model compatibility requirements
- Map transaction codes and categorization

### Research Questions
1. What data structures are needed for ISO 20022 compliance?
2. How do CAMT messages model account statements?
3. What transaction codes (BTCs) are relevant?
4. How to support multi-bank and cross-border scenarios?

### Deliverables
- Message type catalog (CAMT, PACS, PAIN)
- Data model mapping requirements
- Transaction code taxonomy
- Export/import interface specifications

### Sources
- https://www.iso20022.org/
- ISO 20022 message definitions
- Bank implementation guides (Deutsche Bank, JP Morgan)

---

## Task 5: Deposit Products Domain

**File**: `docs/research/05-deposit-products.md`

### Objectives
- Model deposit account types (chequing, savings, fixed-term)
- Define interest calculation patterns
- Document account lifecycle events
- Capture regulatory considerations (reference only)

### Research Questions
1. What position types are needed for deposit accounts?
2. How are interest accrual and capitalization modeled?
3. What events trigger posting rules in deposit accounts?
4. How do maturity and rollover work for term deposits?

### Deliverables
- Deposit product domain model
- Position type taxonomy
- Interest calculation patterns
- Account lifecycle state machine
- Sample product configurations (YAML)

### Sources
- Commercial banking documentation
- Apache Fineract deposit modules
- Industry best practices

---

## Task 6: Credit Products Domain

**File**: `docs/research/06-credit-products.md`

### Objectives
- Model credit product types (term loans, mortgages, credit cards, BNPL)
- Define amortization and repayment patterns
- Document fee structures and penalty calculations
- Capture delinquency and collections concepts

### Research Questions
1. How to model different amortization schedules?
2. What position types are needed for loans (principal, interest, fees, penalties)?
3. How do credit cards differ from installment loans?
4. What events drive credit product posting rules?

### Deliverables
- Credit product domain model
- Amortization calculation patterns
- Payment allocation rules
- Credit limit and utilization tracking
- Sample product configurations (YAML)

### Sources
- Apache Fineract loan modules
- Mortgage industry standards (MISMO)
- Credit card processing documentation

---

## Task 7: Liquidity Management Domain

**File**: `docs/research/07-liquidity-management.md`

### Objectives
- Model sweep and pooling structures
- Define virtual account management architecture
- Document notional vs physical pooling
- Capture cross-currency and cross-border patterns

### Research Questions
1. How do sweep hierarchies and rules work?
2. What is the relationship between physical and virtual accounts?
3. How is notional pooling balance aggregation calculated?
4. What events trigger sweep and pooling operations?

### Deliverables
- Liquidity management domain model
- Sweep rule specification format
- Virtual account architecture
- Pooling calculation patterns
- Sample configurations (YAML)

### Sources
- JP Morgan, Citi liquidity management documentation
- Treasury management system architectures
- SWIFT gpi and multi-bank integration patterns

---

## Task 8: Fees, Billing & Pricing Domain

**File**: `docs/research/08-fees-billing-pricing.md`

### Objectives
- Model fee types (activity, recurring, transaction-based)
- Define consolidated billing architecture
- Document product pricing and bundling
- Capture tiered and volume-based pricing

### Research Questions
1. How are fees calculated and when are they charged?
2. What is the structure of consolidated billing across products?
3. How do product bundles affect pricing?
4. How are fee waivers and promotions modeled?

### Deliverables
- Fee and billing domain model
- Fee calculation rule patterns
- Billing cycle management
- Pricing configuration structures
- Sample configurations (YAML)

### Sources
- Commercial banking fee schedules
- Billing system architectures
- Subscription billing patterns (Zuora, Stripe)

---

## Task 9: Investment Portfolio Domain

**File**: `docs/research/09-investment-portfolio.md`

### Objectives
- Model portfolio accounting structures
- Define position and holding management
- Document corporate actions processing
- Capture performance calculation patterns

### Research Questions
1. How are investment positions different from banking positions?
2. What corporate actions affect portfolio accounting?
3. How is portfolio valuation and NAV calculated?
4. What reporting requirements exist?

### Deliverables
- Investment portfolio domain model
- Position and lot accounting patterns
- Corporate action processing rules
- Performance attribution structures
- Sample configurations (YAML)

### Sources
- FIX protocol specifications
- Investment accounting standards
- Portfolio management system architectures

---

## Task 10: Technology Evaluation Framework

**File**: `docs/research/10-technology-evaluation.md`

### Objectives
- Define evaluation criteria for implementation technology
- Analyze language options (Java, Kotlin, TypeScript, Rust, Go)
- Evaluate database technologies (relational, event store, hybrid)
- Assess deployment models (cloud-native, multi-tenant)

### Research Questions
1. What language features support knowledge-level modeling?
2. What database technology best supports event sourcing + CQRS?
3. What deployment patterns suit multi-tenant SaaS?
4. What are the trade-offs for each technology choice?

### Deliverables
- Technology evaluation criteria matrix
- Language comparison analysis
- Database technology comparison
- Deployment architecture options
- Recommendation framework (not final recommendations)

### Sources
- Thought Machine Vault architecture
- Temenos Transact technology
- Cloud-native banking implementations

---

## Final Synthesis Document

**File**: `docs/research-final.md`

### Structure

```markdown
1. Executive Summary
2. Research Synthesis
   2.1 Foundational Patterns
   2.2 Industry Standards Alignment
   2.3 Domain Analysis
3. Unified Domain Model
   3.1 Strategic Design (Systems, Domains, Bounded Contexts)
   3.2 Tactical Design (Aggregates, Entities, Value Objects)
   3.3 Domain Stories (Key Workflows)
4. Knowledge-Level Architecture
   4.1 Product Configuration Metamodel
   4.2 Posting Rule Specification
   4.3 Schedule and Calendar Framework
5. Technology Evaluation Summary
6. YAML Design Documents
   6.1 Strategic DDD (strategic-design.yaml)
   6.2 Tactical DDD (tactical-design.yaml)
   6.3 Domain Stories (domain-stories.yaml)
7. Appendices
   A. Complete Research Topic Summaries
   B. Glossary of Terms
   C. Reference Links
```

### YAML Output Files

Following [eng-schemas](https://github.com/FreeSideNomad/eng-schemas) format:

| File | Schema | Content |
|------|--------|---------|
| `design/strategic-design.yaml` | ddd-strategic | System, domains, bounded contexts, context mappings |
| `design/tactical-design.yaml` | ddd-tactical | Aggregates, entities, value objects, repositories, services |
| `design/domain-stories.yaml` | ddd-stories | Key workflows with actors, commands, events, policies |

---

## Parallel Execution Guidelines

### Task Independence
Each task can be executed independently and in parallel. Tasks 1-4 provide foundational context that informs Tasks 5-9, but parallel execution is still possible with cross-referencing during synthesis.

### Output Format
Each research file should follow this structure:

```markdown
# {Topic Title}

## Summary
[2-3 paragraph executive summary]

## Research Questions Addressed
[Numbered list with findings]

## Key Findings

### {Finding Category 1}
[Detailed findings with diagrams/tables]

### {Finding Category 2}
[Detailed findings]

## Domain Model Elements
[Entities, value objects, aggregates identified]

## Patterns Identified
[Reusable patterns extracted]

## Sample YAML Configurations
[Code blocks with example configurations]

## Integration Points
[How this connects to other research topics]

## Sources and References
[Numbered reference list]

## Open Questions
[Questions requiring further research or decisions]
```

### Cross-References
- Use `[See: 01-analysis-patterns.md#section]` for cross-topic references
- Maintain consistent terminology across all documents
- Track shared entities and value objects for synthesis

---

## Success Criteria

1. **Completeness**: All 10 research topics thoroughly documented
2. **Consistency**: Unified terminology and model alignment
3. **Traceability**: Clear mapping from research to final design
4. **Actionability**: YAML documents ready for implementation guidance
5. **No Information Loss**: research-final.md contains all insights from individual topics
