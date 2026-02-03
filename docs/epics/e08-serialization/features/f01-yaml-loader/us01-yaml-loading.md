# US01: YAML Loading

> **Status**: Not Started
> **Parent Feature**: [F01: YAML Loader](f01-yaml-loader.md)
> **Story Points**: 3

## User Story

**As a** system administrator
**I want** to load product configurations from YAML
**So that** products can be defined without code changes

## Acceptance Criteria

### LoadFromFile
- [ ] Reads YAML file from disk
- [ ] Returns fully populated AccountType
- [ ] Throws FileNotFoundException for missing files

### LoadFromString
- [ ] Parses YAML string directly
- [ ] Useful for testing and embedded configs

### Naming Convention
- [ ] `position_types` → PositionTypes
- [ ] `transaction_type_name` → TransactionTypeName
- [ ] `end_of_day` → EndOfDay (enum)

### Reference Files
- [ ] Loads savings_account.yaml successfully
- [ ] Loads loan.yaml successfully
- [ ] All nested types populate correctly

## Test Cases

```csharp
var loader = new YamlConfigurationLoader();

// Load from string
var yaml = @"
name: test_account
label: Test Account
position_types:
  - name: current
    label: Current Balance
";

var accountType = loader.LoadFromString(yaml);
Assert.Equal("test_account", accountType.Name);
Assert.Single(accountType.PositionTypes);
Assert.Equal("current", accountType.PositionTypes[0].Name);

// Load from file
var savings = loader.LoadFromFile("config/products/savings_account.yaml");
Assert.NotNull(savings);
Assert.True(savings.PositionTypes.Count > 0);
Assert.True(savings.TransactionTypes.Count > 0);
```

## Sample YAML Structure

```yaml
name: savingsAccount
label: Savings Account

position_types:
  - name: current
    label: Current Balance
  - name: accrued
    label: Interest Accrued

transaction_types:
  - name: deposit
    label: Deposit
    position_rules:
      - operation: credit
        position_type_name: current

rate_types:
  interest:
    name: interest
    label: Interest Rate
    rate_tiers:
      "2024-01-01":
        - from_amount: 0
          to_amount: 10000
          rate: 0.03
```

---

*Last Updated: 2026-02-03*
