using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Tests.Helpers;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Configuration;

/// <summary>
/// Tests for loading AccountType from YAML files extracted from CreditPlus.
/// </summary>
public class AccountTypeLoaderTests
{
    [Fact]
    public void LoadFromYaml_ValidYaml_ReturnsAccountType()
    {
        // Arrange
        var yaml = """
            accountType:
              name: TestProduct
              label: Test Product
              positionTypes:
                - name: Principal
                  label: Principal Balance
                - name: InterestAccrued
                  label: Interest Accrued
              transactionTypes:
                - name: Advance
                  label: Advance
                  positionRules:
                    - operation: Credit
                      positionTypeName: Principal
                - name: InterestAccrual
                  label: Interest Accrual
                  maximumPrecision: true
                  positionRules:
                    - operation: Credit
                      positionTypeName: InterestAccrued
            """;

        // Act
        var accountType = AccountTypeLoader.LoadFromYaml(yaml);

        // Assert
        accountType.Name.Should().Be("TestProduct");
        accountType.Label.Should().Be("Test Product");
        accountType.PositionTypes.Should().HaveCount(2);
        accountType.TransactionTypes.Should().HaveCount(2);
    }

    [Fact]
    public void LoadFromYaml_TransactionWithMultiplePositionRules_LoadsCorrectly()
    {
        // Arrange
        var yaml = """
            accountType:
              name: TestProduct
              label: Test Product
              positionTypes:
                - name: Principal
                  label: Principal
                - name: InterestAccrued
                  label: Interest Accrued
                - name: InterestCapitalized
                  label: Interest Capitalized
              transactionTypes:
                - name: InterestCapitalized
                  label: Interest Capitalized
                  positionRules:
                    - operation: Debit
                      positionTypeName: InterestAccrued
                    - operation: Credit
                      positionTypeName: InterestCapitalized
                    - operation: Credit
                      positionTypeName: Principal
            """;

        // Act
        var accountType = AccountTypeLoader.LoadFromYaml(yaml);

        // Assert
        var interestCap = accountType.TransactionTypes.First(t => t.Name == "InterestCapitalized");
        interestCap.PositionRules.Should().HaveCount(3);

        interestCap.PositionRules[0].Operation.Should().Be(TransactionOperation.Debit);
        interestCap.PositionRules[0].PositionTypeName.Should().Be("InterestAccrued");

        interestCap.PositionRules[1].Operation.Should().Be(TransactionOperation.Credit);
        interestCap.PositionRules[1].PositionTypeName.Should().Be("InterestCapitalized");

        interestCap.PositionRules[2].Operation.Should().Be(TransactionOperation.Credit);
        interestCap.PositionRules[2].PositionTypeName.Should().Be("Principal");
    }

    [Fact]
    public void LoadFromYaml_MaximumPrecisionFlag_LoadsCorrectly()
    {
        // Arrange
        var yaml = """
            accountType:
              name: TestProduct
              label: Test Product
              positionTypes:
                - name: InterestAccrued
                  label: Interest Accrued
              transactionTypes:
                - name: InterestAccrual
                  label: Interest Accrual
                  maximumPrecision: true
                  positionRules:
                    - operation: Credit
                      positionTypeName: InterestAccrued
                - name: InterestPayment
                  label: Interest Payment
                  positionRules:
                    - operation: Debit
                      positionTypeName: InterestAccrued
            """;

        // Act
        var accountType = AccountTypeLoader.LoadFromYaml(yaml);

        // Assert
        var accrual = accountType.TransactionTypes.First(t => t.Name == "InterestAccrual");
        accrual.MaximumPrecision.Should().BeTrue();

        var payment = accountType.TransactionTypes.First(t => t.Name == "InterestPayment");
        payment.MaximumPrecision.Should().BeFalse();
    }

    [Theory]
    [InlineData("loan-given.yaml", "LoanGiven", 5, 10)]
    [InlineData("funding-taken.yaml", "FundingTaken", 5, 10)]
    [InlineData("swap-given.yaml", "SwapGiven", 5, 10)]
    [InlineData("swap-taken.yaml", "SwapTaken", 5, 10)]
    [InlineData("fee-income.yaml", "FeeIncome", 11, 16)]
    [InlineData("fee-expense.yaml", "FeeExpense", 9, 14)]
    public void Load_CreditPlusProduct_LoadsSuccessfully(
        string fileName,
        string expectedName,
        int expectedPositionTypes,
        int expectedTransactionTypes)
    {
        // Act
        var accountType = AccountTypeLoader.Load(fileName);

        // Assert
        accountType.Name.Should().Be(expectedName);
        accountType.PositionTypes.Should().HaveCount(expectedPositionTypes);
        accountType.TransactionTypes.Should().HaveCount(expectedTransactionTypes);
    }

    [Fact]
    public void Load_LoanGiven_HasCorrectPositionTypes()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        var positionNames = accountType.PositionTypes.Select(p => p.Name).ToList();
        positionNames.Should().Contain("Principal");
        positionNames.Should().Contain("InterestAccrued");
        positionNames.Should().Contain("InterestCapitalised");
        positionNames.Should().Contain("ConversionInterest");
        positionNames.Should().Contain("EarlyRedemptionFee");
    }

    [Fact]
    public void Load_LoanGiven_HasCorrectTransactionTypes()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        var transactionNames = accountType.TransactionTypes.Select(t => t.Name).ToList();
        transactionNames.Should().Contain("Advance");
        transactionNames.Should().Contain("AdditionalAdvance");
        transactionNames.Should().Contain("Redemption");
        transactionNames.Should().Contain("InterestAccrued");
        transactionNames.Should().Contain("InterestCapitalised");
        transactionNames.Should().Contain("InterestPayment");
    }

    [Fact]
    public void Load_LoanGiven_AdvanceTransactionCreditsToPosition()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        var advance = accountType.TransactionTypes.First(t => t.Name == "Advance");
        advance.PositionRules.Should().ContainSingle();
        advance.PositionRules[0].Operation.Should().Be(TransactionOperation.Credit);
        advance.PositionRules[0].PositionTypeName.Should().Be("Principal");
    }

    [Fact]
    public void Load_LoanGiven_RedemptionTransactionDebitsFromPrincipal()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        var redemption = accountType.TransactionTypes.First(t => t.Name == "Redemption");
        redemption.PositionRules.Should().ContainSingle();
        redemption.PositionRules[0].Operation.Should().Be(TransactionOperation.Debit);
        redemption.PositionRules[0].PositionTypeName.Should().Be("Principal");
    }

    [Fact]
    public void Load_LoanGiven_InterestCapitalisedHasMultipleRules()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        var interestCap = accountType.TransactionTypes.First(t => t.Name == "InterestCapitalised");
        interestCap.PositionRules.Should().HaveCount(3);

        // Should debit InterestAccrued, credit InterestCapitalised, and credit Principal
        var operations = interestCap.PositionRules
            .Select(r => (r.Operation, r.PositionTypeName))
            .ToList();

        operations.Should().Contain((TransactionOperation.Debit, "InterestAccrued"));
        operations.Should().Contain((TransactionOperation.Credit, "InterestCapitalised"));
        operations.Should().Contain((TransactionOperation.Credit, "Principal"));
    }

    [Fact]
    public void Load_LoanGiven_AccrualTransactionsHaveMaximumPrecision()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        var interestAccrued = accountType.TransactionTypes.First(t => t.Name == "InterestAccrued");
        interestAccrued.MaximumPrecision.Should().BeTrue();

        var fxResultInterest = accountType.TransactionTypes.First(t => t.Name == "FxResultInterest");
        fxResultInterest.MaximumPrecision.Should().BeTrue();
    }

    [Fact]
    public void GetAvailableFiles_ReturnsAllYamlFiles()
    {
        // Act
        var files = AccountTypeLoader.GetAvailableFiles().ToList();

        // Assert
        files.Should().Contain("loan-given.yaml");
        files.Should().Contain("funding-taken.yaml");
        files.Should().Contain("swap-given.yaml");
        files.Should().Contain("fee-income.yaml");
        files.Should().HaveCountGreaterThanOrEqualTo(7);
    }

    [Fact]
    public void Load_AllCreditPlusProducts_LoadWithoutErrors()
    {
        // Arrange
        var files = AccountTypeLoader.GetAvailableFiles();

        // Act & Assert
        foreach (var file in files)
        {
            var act = () => AccountTypeLoader.Load(file);
            act.Should().NotThrow($"Failed to load {file}");
        }
    }

    [Fact]
    public void Load_AllCreditPlusProducts_HavePositionTypesAndTransactionTypes()
    {
        // Arrange
        var files = AccountTypeLoader.GetAvailableFiles();

        // Act & Assert
        foreach (var file in files)
        {
            var accountType = AccountTypeLoader.Load(file);

            accountType.Name.Should().NotBeNullOrEmpty($"Name should be set for {file}");
            accountType.Label.Should().NotBeNullOrEmpty($"Label should be set for {file}");
            accountType.PositionTypes.Should().NotBeEmpty($"PositionTypes should exist for {file}");
            accountType.TransactionTypes.Should().NotBeEmpty($"TransactionTypes should exist for {file}");
        }
    }

    [Fact]
    public void Load_AllCreditPlusProducts_AllTransactionRulesReferenceValidPositions()
    {
        // Arrange
        var files = AccountTypeLoader.GetAvailableFiles();

        // Act & Assert
        foreach (var file in files)
        {
            var accountType = AccountTypeLoader.Load(file);
            var positionNames = accountType.PositionTypes.Select(p => p.Name).ToHashSet();

            foreach (var tt in accountType.TransactionTypes)
            {
                foreach (var rule in tt.PositionRules)
                {
                    positionNames.Should().Contain(rule.PositionTypeName,
                        $"Transaction '{tt.Name}' in {file} references unknown position '{rule.PositionTypeName}'");
                }
            }
        }
    }

    [Fact]
    public void Load_LoanGiven_HasDateTypes()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        accountType.DateTypes.Should().HaveCount(3);

        var dateNames = accountType.DateTypes.Select(d => d.Name).ToList();
        dateNames.Should().Contain("StartDate");
        dateNames.Should().Contain("EndDate");
        dateNames.Should().Contain("AccrualStart");
    }

    [Fact]
    public void Load_LoanGiven_AccrualStartHasDefaultExpression()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        var accrualStart = accountType.DateTypes.First(d => d.Name == "AccrualStart");
        accrualStart.DefaultExpression.Should().Be("StartDate");
        accrualStart.ValueExpression.Should().BeNull();

        var startDate = accountType.DateTypes.First(d => d.Name == "StartDate");
        startDate.DefaultExpression.Should().BeNull();
        startDate.ValueExpression.Should().BeNull();
    }

    [Fact]
    public void LoadFromYaml_DateTypes_LoadsCorrectly()
    {
        // Arrange
        var yaml = """
            accountType:
              name: TestProduct
              label: Test Product
              positionTypes:
                - name: Principal
                  label: Principal
              transactionTypes:
                - name: Advance
                  label: Advance
              dateTypes:
                - name: StartDate
                  label: Start Date
                - name: EndDate
                  label: End Date
                - name: OptionalDate
                  label: Optional Date
                  required: false
            """;

        // Act
        var accountType = AccountTypeLoader.LoadFromYaml(yaml);

        // Assert
        accountType.DateTypes.Should().HaveCount(3);

        var startDate = accountType.DateTypes.First(d => d.Name == "StartDate");
        startDate.Label.Should().Be("Start Date");
        startDate.Required.Should().BeTrue();

        var optionalDate = accountType.DateTypes.First(d => d.Name == "OptionalDate");
        optionalDate.Required.Should().BeFalse();
    }

    [Fact]
    public void LoadFromYaml_DateExpressions_LoadsCorrectly()
    {
        // Arrange
        var yaml = """
            accountType:
              name: TestProduct
              label: Test Product
              positionTypes:
                - name: Principal
                  label: Principal
              transactionTypes:
                - name: Advance
                  label: Advance
              dateTypes:
                - name: StartDate
                  label: Start Date
                - name: EndDate
                  label: End Date
                  defaultExpression: StartDate.AddYears(25)
                - name: MaturityDate
                  label: Maturity Date
                  valueExpression: EndDate
            """;

        // Act
        var accountType = AccountTypeLoader.LoadFromYaml(yaml);

        // Assert
        var startDate = accountType.DateTypes.First(d => d.Name == "StartDate");
        startDate.DefaultExpression.Should().BeNull();
        startDate.ValueExpression.Should().BeNull();

        var endDate = accountType.DateTypes.First(d => d.Name == "EndDate");
        endDate.DefaultExpression.Should().Be("StartDate.AddYears(25)");
        endDate.ValueExpression.Should().BeNull();

        var maturityDate = accountType.DateTypes.First(d => d.Name == "MaturityDate");
        maturityDate.ValueExpression.Should().Be("EndDate");
        maturityDate.DefaultExpression.Should().BeNull();
    }

    [Fact]
    public void LoadFromYaml_PropertyTypes_LoadsCorrectly()
    {
        // Arrange
        var yaml = """
            accountType:
              name: TestProduct
              label: Test Product
              positionTypes:
                - name: Principal
                  label: Principal
              transactionTypes:
                - name: Advance
                  label: Advance
              propertyTypes:
                - name: LoanAmount
                  label: Loan Amount
                  dataType: Number
                - name: Notes
                  label: Notes
                  dataType: Text
                  required: false
            """;

        // Act
        var accountType = AccountTypeLoader.LoadFromYaml(yaml);

        // Assert
        accountType.PropertyTypes.Should().HaveCount(2);

        var loanAmount = accountType.PropertyTypes.First(p => p.Name == "LoanAmount");
        loanAmount.Label.Should().Be("Loan Amount");
        loanAmount.DataType.Should().Be(DataType.Number);
        loanAmount.Required.Should().BeTrue();

        var notes = accountType.PropertyTypes.First(p => p.Name == "Notes");
        notes.Label.Should().Be("Notes");
        notes.DataType.Should().Be(DataType.Text);
        notes.Required.Should().BeFalse();
    }

    [Fact]
    public void Load_LoanGiven_HasPropertyTypes()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        accountType.PropertyTypes.Should().HaveCountGreaterThanOrEqualTo(1);

        var propertyNames = accountType.PropertyTypes.Select(p => p.Name).ToList();
        propertyNames.Should().Contain("Advance");
    }

    [Fact]
    public void Load_LoanGiven_PropertyTypesAreNumberType()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        foreach (var propertyType in accountType.PropertyTypes)
        {
            propertyType.DataType.Should().Be(DataType.Number,
                $"PropertyType '{propertyType.Name}' should be Number type");
        }
    }

    [Fact]
    public void Load_LoanGiven_HasScheduleTypes()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert
        accountType.ScheduleTypes.Should().HaveCount(3);

        var scheduleNames = accountType.ScheduleTypes.Select(s => s.Name).ToList();
        scheduleNames.Should().Contain("Accrual");
        scheduleNames.Should().Contain("Interest");
        scheduleNames.Should().Contain("Redemption");
    }

    [Fact]
    public void Load_LoanGiven_AccrualScheduleHasCorrectConfiguration()
    {
        // Act
        var accountType = AccountTypeLoader.Load("loan-given.yaml");

        // Assert - Accrual is Daily
        var accrual = accountType.ScheduleTypes.First(s => s.Name == "Accrual");
        accrual.Label.Should().Be("Accrual");
        accrual.Frequency.Should().Be(ScheduleFrequency.Daily);
        accrual.IntervalExpression.Should().Be("1");
        accrual.StartDateExpression.Should().Be("AccrualStart");
        accrual.EndType.Should().Be(ScheduleEndType.NoEnd);
        accrual.BusinessDayAdjustment.Should().Be(BusinessDayAdjustment.NoAdjustment);

        // Assert - Interest and Redemption are Monthly
        var interest = accountType.ScheduleTypes.First(s => s.Name == "Interest");
        interest.Frequency.Should().Be(ScheduleFrequency.Monthly);

        var redemption = accountType.ScheduleTypes.First(s => s.Name == "Redemption");
        redemption.Frequency.Should().Be(ScheduleFrequency.Monthly);
    }

    [Fact]
    public void Load_AllCreditPlusProducts_HaveScheduleTypes()
    {
        // Arrange
        var files = AccountTypeLoader.GetAvailableFiles();

        // Act & Assert
        foreach (var file in files)
        {
            var accountType = AccountTypeLoader.Load(file);
            accountType.ScheduleTypes.Should().NotBeEmpty($"ScheduleTypes should exist for {file}");
        }
    }
}
