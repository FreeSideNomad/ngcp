# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This repository contains research on designing a **configuration-driven core banking platform**. The design principles are based on **knowledge-level modeling** as described in Martin Fowler's "Analysis Patterns: Reusable Object Models".

### Research Scope

The platform should support servicing of:
- **Deposit Accounts**: Chequing, savings, fixed-term deposits
- **Credit Products**: Term loans, mortgages, credit cards
- **Liquidity Management**: Sweeps, notional balance pooling, virtual account management
- **Fees & Billing**: Activity fees, recurring fees, consolidated billing
- **Pricing**: Product pricing, product bundling
- **Investment**: Portfolio accounting

### Reference Implementations

Study these open-source examples of configuration-driven account systems:
- https://github.com/FreeSideNomad/transaction-accounts
- https://github.com/igormusich/transactrules-accounts

## Repository Structure

```
source/           # Reference materials and source documents
  analysis-patterns.md   # Martin Fowler's Analysis Patterns book content
docs/             # Research documentation (to be created)
  research-proposal.md   # Main research proposal
```

## Key Concepts

### Knowledge-Level Modeling
From Analysis Patterns Chapter 6 (Inventory and Accounting):
- **Accounts**: Containers that accumulate effects of transactions
- **Transactions/Entries**: Record value changes in accounts
- **Posting Rules**: Define how business events create entries (knowledge level)
- **Summary Accounts**: Aggregate balances from detail accounts
- **Memo Accounts**: Track non-monetary quantities

The core design principle separates:
- **Operational Level**: Actual account instances and transactions
- **Knowledge Level**: Rules and configurations that define product behavior

## Research Approach

This research is **language-agnostic** - focus on domain modeling and architecture patterns rather than implementation technology. Implementation language will be decided based on criteria defined later.

## Working Guidelines

- When researching, conduct comprehensive web searches for: products, systems, research papers, and industry standards relevant to core banking design
- Document findings with clear references to sources
- Maintain separation between conceptual models and implementation details
- Cross-reference patterns from Analysis Patterns book when applicable
