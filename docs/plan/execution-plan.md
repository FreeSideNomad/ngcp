# Execution Plan: Account Servicing Phase 1

> **Status**: DRAFT
> **Created**: 2026-02-03
> **Target Coverage**: 80% line and branch coverage
> **Execution Model**: Parallel waves with dependency gates

## Overview

This plan organizes the implementation into parallel execution waves, maximizing throughput while respecting dependencies. Each wave completes before the next begins, with continuous integration validating coverage gates.

## Dependency Analysis

```
                    ┌─────────────┐
                    │ E01: Prims  │ ◄── Wave 1
                    └──────┬──────┘
                           │
          ┌────────────────┼────────────────┐
          │                │                │
          ▼                ▼                ▼
    ┌───────────┐    ┌───────────┐    ┌───────────┐
    │E02: Config│    │E06: Cal   │    │E07: Solver│ ◄── Wave 2
    └─────┬─────┘    └─────┬─────┘    └───────────┘
          │                │
          ├────────────────┤
          │                │
          ▼                ▼
    ┌───────────┐    ┌───────────┐
    │E03: Runtim│◄───│E08: Serial│         ◄── Wave 3
    └─────┬─────┘    └───────────┘
          │
          ▼
    ┌───────────┐
    │E04: Expr  │                          ◄── Wave 4
    └─────┬─────┘
          │
          ▼
    ┌───────────┐
    │E05: Valuat│◄─── integrates E06, E07  ◄── Wave 5
    └───────────┘
```

## Execution Waves

### Wave 1: Foundation (Days 1-3)

**Parallel Streams: 2**

| Stream | Epic | Features | Stories | Est. Points |
|--------|------|----------|---------|-------------|
| 1A | E01: Core Primitives | F01-F03 (Money, RateTier, DayCount) | 8 | 12 |
| 1B | E01: Core Primitives | F04-F05 (Schedule Enums, Transaction Enums) | 6 | 6 |

**Deliverables:**
- `AccountServicing.Domain/Primitives/` fully implemented
- Unit tests with 80%+ coverage
- No external dependencies

**Coverage Gate:**
```bash
dotnet test --collect:"XPlat Code Coverage" \
  --filter "FullyQualifiedName~Primitives" \
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover
# Required: 80% line, 80% branch
```

---

### Wave 2: Configuration + Supporting Epics (Days 4-8)

**Parallel Streams: 3**

| Stream | Epic | Features | Stories | Est. Points |
|--------|------|----------|---------|-------------|
| 2A | E02: Configuration (Part 1) | F01-F05 (Position, Transaction, Rate, Schedule, Scheduled) | 8 | 12 |
| 2B | E02: Configuration (Part 2) | F06-F10 (Triggered, Property, Date, Instalment, AccountType) | 6 | 10 |
| 2C | E06: Calendar + E07: Solver | F01 each (Calendar, BrentSolver) | 2 | 8 |

**Dependencies:**
- Wave 1 complete (Primitives available)

**Deliverables:**
- `AccountServicing.Domain/Configuration/` fully implemented
- `AccountServicing.Domain/Calendar/` fully implemented
- `AccountServicing.Domain/Amortization/` fully implemented
- Unit tests with 80%+ coverage per namespace

**Coverage Gate:**
```bash
# Configuration coverage
dotnet test --filter "FullyQualifiedName~Configuration"
# Calendar coverage
dotnet test --filter "FullyQualifiedName~Calendar"
# Amortization coverage
dotnet test --filter "FullyQualifiedName~Amortization"
# All must achieve 80% line, 80% branch
```

---

### Wave 3: Runtime + Serialization (Days 9-12)

**Parallel Streams: 2**

| Stream | Epic | Features | Stories | Est. Points |
|--------|------|----------|---------|-------------|
| 3A | E03: Runtime Model | F01-F05 (Position, Transaction, Schedule, PropertyValue, Account) | 6 | 14 |
| 3B | E08: Serialization | F01 (YAML Loader) | 1 | 3 |

**Dependencies:**
- Wave 2 complete (Configuration types available)

**Deliverables:**
- `AccountServicing.Domain/Runtime/` fully implemented
- `AccountServicing.Domain/Serialization/` fully implemented
- Integration: YAML → AccountType → Account initialization
- Unit tests with 80%+ coverage

**Integration Test:**
```csharp
[Fact]
public void CanLoadYamlAndInitializeAccount()
{
    var loader = new YamlConfigurationLoader();
    var accountType = loader.LoadFromFile("savings_account.yaml");

    var account = new Account(expressionEngine)
    {
        StartDate = new DateOnly(2024, 1, 1),
        AccountTypeName = accountType.Name
    };
    account.Properties["monthlyFee"] = 5.00m;
    account.Initialize(accountType);

    Assert.True(account.Positions.ContainsKey("current"));
    Assert.True(account.Schedules.ContainsKey("accrual"));
}
```

---

### Wave 4: Expression Engine (Days 13-15)

**Parallel Streams: 2**

| Stream | Epic | Features | Stories | Est. Points |
|--------|------|----------|---------|-------------|
| 4A | E04: Expression Engine | F01-F02 (Interface, Flee Implementation) | 2 | 7 |
| 4B | E04: Expression Engine | F03 (Banking Functions) | 1 | 3 |

**Dependencies:**
- Wave 3 complete (Runtime types available for context binding)

**Deliverables:**
- `AccountServicing.Domain/Expressions/` fully implemented
- Flee integration working
- Banking functions available in expressions
- Unit tests with 80%+ coverage

**Expression Test Suite:**
```csharp
[Theory]
[InlineData("100 * 0.05 / 365", 0.0136986)]
[InlineData("account.current", 10000)]
[InlineData("accountType.interest.GetRate(value_date, 5000)", 0.03)]
[InlineData("Round(123.456, 2)", 123.46)]
public void ExpressionEvaluatesCorrectly(string expr, decimal expected)
{
    var result = engine.Evaluate<decimal>(expr, context);
    Assert.Equal(expected, result, precision: 4);
}
```

---

### Wave 5: Valuation + Integration (Days 16-20)

**Parallel Streams: 2**

| Stream | Epic | Features | Stories | Est. Points |
|--------|------|----------|---------|-------------|
| 5A | E05: Account Valuation | F01-F03 (Day Processing, Forecasting, Tracing) | 3 | 8 |
| 5B | Integration Testing | Cross-epic integration | - | 5 |

**Dependencies:**
- Wave 4 complete (Expression engine available)
- E06, E07 from Wave 2 (Calendar, Solver for integration)

**Deliverables:**
- `AccountServicing.Domain/Valuation/` fully implemented
- Full savings account forecast working
- Full loan account with instalment solving working
- Integration tests passing

**Integration Tests:**
```csharp
[Fact]
public void SavingsAccountForecast_MatchesPythonReference()
{
    // Load reference configuration
    var accountType = loader.LoadFromFile("savings_account.yaml");

    // Create and initialize account
    var account = CreateSavingsAccount(accountType);

    // Deposit $10,000 on day 1
    var externals = new Dictionary<DateOnly, List<ExternalTransaction>>
    {
        [new DateOnly(2024, 1, 1)] = [Deposit(10000)]
    };

    // Forecast full year
    var valuation = new AccountValuation(account, accountType, engine, today, trace: true);
    valuation.Forecast(new DateOnly(2024, 12, 31), externals);

    // Verify against Python reference values
    Assert.Equal(10285.73m, account.Positions["current"].Amount.Amount, precision: 2);
}

[Fact]
public void LoanAccount_SolvesCorrectPayment()
{
    var accountType = loader.LoadFromFile("loan.yaml");
    var account = CreateLoanAccount(accountType, principal: 100000, termYears: 5);

    var valuation = new AccountValuation(account, accountType, engine, today);
    var payment = valuation.SolveInstalment();

    // Verify payment amount
    Assert.Equal(1933.28m, payment.Amount, precision: 2);

    // Verify zero principal at maturity
    valuation.InitAccount();
    valuation.Forecast(account.Dates["end_date"], new());
    Assert.True(Math.Abs(account.Positions["principal"].Amount.Amount) < 0.01m);
}
```

---

### Wave 6: Hardening (Days 21-23)

**Parallel Streams: 3**

| Stream | Focus | Activities |
|--------|-------|------------|
| 6A | Coverage Gaps | Identify and fill coverage gaps to reach 80% |
| 6B | Edge Cases | Add tests for boundary conditions, error paths |
| 6C | Documentation | XML docs, README updates, API documentation |

**Coverage Analysis:**
```bash
# Generate detailed coverage report
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:**/coverage.cobertura.xml -targetdir:coveragereport

# Identify uncovered lines
# Focus on:
# - Exception paths
# - Boundary conditions
# - Null handling
# - Edge cases in date calculations
```

---

## Test Coverage Strategy

### Coverage Requirements

| Metric | Target | Enforcement |
|--------|--------|-------------|
| Line Coverage | 80% | CI gate |
| Branch Coverage | 80% | CI gate |
| Method Coverage | 90% | Warning |

### Test Categories

```csharp
// Unit tests - isolated component testing
[Trait("Category", "Unit")]
public class MoneyTests { }

// Integration tests - cross-component
[Trait("Category", "Integration")]
public class SavingsAccountIntegrationTests { }

// Snapshot tests - golden file comparison
[Trait("Category", "Snapshot")]
public class TransactionTraceSnapshotTests { }
```

### Coverage by Namespace

| Namespace | Line Target | Branch Target | Priority |
|-----------|-------------|---------------|----------|
| Primitives | 95% | 90% | P0 |
| Configuration | 85% | 80% | P0 |
| Runtime | 85% | 80% | P0 |
| Expressions | 80% | 75% | P0 |
| Valuation | 80% | 75% | P0 |
| Calendar | 90% | 85% | P1 |
| Amortization | 85% | 80% | P1 |
| Serialization | 80% | 75% | P0 |

### Test Data Management

```
tests/
├── AccountServicing.Domain.Tests/
│   ├── Primitives/
│   ├── Configuration/
│   ├── Runtime/
│   ├── Expressions/
│   ├── Valuation/
│   ├── Calendar/
│   ├── Amortization/
│   └── Serialization/
├── AccountServicing.Integration.Tests/
│   ├── SavingsAccountTests.cs
│   ├── LoanAccountTests.cs
│   └── Fixtures/
│       ├── savings_account.yaml
│       ├── loan.yaml
│       └── expected_results.json
└── AccountServicing.Architecture.Tests/
    └── DependencyTests.cs
```

---

## CI/CD Pipeline

### Pull Request Checks

```yaml
# .github/workflows/pr-check.yml
name: PR Check

on:
  pull_request:
    branches: [main]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore

      - name: Test with Coverage
        run: |
          dotnet test --no-build \
            --collect:"XPlat Code Coverage" \
            --results-directory ./coverage

      - name: Check Coverage
        run: |
          # Install coverage tool
          dotnet tool install -g dotnet-coverage

          # Merge coverage files
          dotnet-coverage merge ./coverage/**/*.cobertura.xml \
            --output ./coverage/merged.xml --output-format cobertura

          # Check thresholds
          dotnet-coverage check ./coverage/merged.xml \
            --threshold-line 80 \
            --threshold-branch 80
```

### Coverage Badge

```markdown
![Coverage](https://img.shields.io/badge/coverage-80%25-green)
```

---

## Resource Allocation

### Team Structure (Recommended)

| Role | Count | Waves | Focus |
|------|-------|-------|-------|
| Senior Dev | 2 | All | Architecture, complex algorithms |
| Mid Dev | 2 | 2-5 | Feature implementation |
| QA/Test | 1 | 3-6 | Test coverage, integration |

### Parallel Stream Assignment

```
Wave 1 (2 streams):
  Stream 1A: Senior Dev 1
  Stream 1B: Senior Dev 2

Wave 2 (3 streams):
  Stream 2A: Senior Dev 1
  Stream 2B: Mid Dev 1
  Stream 2C: Senior Dev 2

Wave 3 (2 streams):
  Stream 3A: Senior Dev 1 + Mid Dev 1
  Stream 3B: Mid Dev 2

Wave 4 (2 streams):
  Stream 4A: Senior Dev 2
  Stream 4B: Mid Dev 1

Wave 5 (2 streams):
  Stream 5A: Senior Dev 1
  Stream 5B: Senior Dev 2 + QA

Wave 6 (3 streams):
  Stream 6A: Mid Dev 1 + QA
  Stream 6B: Mid Dev 2
  Stream 6C: Senior Dev 1
```

---

## Timeline Summary

```
Week 1: ████████████████████████████████████████
        Wave 1 (D1-3)    Wave 2 (D4-8)

Week 2: ████████████████████████████████████████
        Wave 2 (cont)    Wave 3 (D9-12)

Week 3: ████████████████████████████████████████
        Wave 3 (cont)    Wave 4 (D13-15)    Wave 5 (D16-20)

Week 4: ████████████████████████████████████████
        Wave 5 (cont)    Wave 6 (D21-23)    Buffer
```

| Wave | Days | Calendar | Deliverable |
|------|------|----------|-------------|
| 1 | 1-3 | Week 1 | Primitives complete |
| 2 | 4-8 | Week 1-2 | Configuration, Calendar, Solver |
| 3 | 9-12 | Week 2 | Runtime, Serialization |
| 4 | 13-15 | Week 3 | Expression Engine |
| 5 | 16-20 | Week 3-4 | Valuation, Integration |
| 6 | 21-23 | Week 4 | Hardening, 80% coverage |

**Total Duration: 23 working days (~5 weeks)**

---

## Risk Mitigation

### Risk: Coverage Gaps

**Mitigation:**
- Run coverage checks daily, not just at wave end
- Pair testing with implementation
- Use mutation testing to find weak tests

```bash
# Mutation testing with Stryker
dotnet stryker --project AccountServicing.Domain.csproj
```

### Risk: Flee Expression Complexity

**Mitigation:**
- Prototype Flee integration early (Day 4-5 spike)
- Have fallback plan for custom expression parser
- Document all expression patterns used

### Risk: Python Reference Mismatch

**Mitigation:**
- Export Python test cases as JSON fixtures
- Create comparison tests early
- Allow for documented precision differences

---

## Definition of Done

### Per User Story
- [ ] Implementation complete
- [ ] Unit tests written (80% coverage for touched code)
- [ ] Code reviewed
- [ ] XML documentation for public APIs
- [ ] No compiler warnings

### Per Feature
- [ ] All user stories complete
- [ ] Feature-level integration test
- [ ] 80% line coverage
- [ ] 80% branch coverage

### Per Epic
- [ ] All features complete
- [ ] Epic integration tests pass
- [ ] Architecture tests pass (dependency rules)
- [ ] Documentation updated

### Phase 1 Complete
- [ ] All epics complete
- [ ] Overall 80%+ line coverage
- [ ] Overall 80%+ branch coverage
- [ ] Savings account reference test passes
- [ ] Loan account reference test passes
- [ ] All YAML configs from Python repo load successfully

---

*Last Updated: 2026-02-03*
