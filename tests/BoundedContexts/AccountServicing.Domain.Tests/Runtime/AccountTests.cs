using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class AccountTests
{
    [Fact]
    public void Account_Creation_SetsProperties()
    {
        var startDate = new DateOnly(2024, 1, 1);

        var account = new Account(startDate, "SAVINGS");

        account.StartDate.Should().Be(startDate);
        account.AccountTypeName.Should().Be("SAVINGS");
    }

    [Fact]
    public void Account_NewAccount_HasEmptyCollections()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");

        account.Positions.Should().BeEmpty();
        account.ValueDatedProperties.Should().BeEmpty();
        account.Properties.Should().BeEmpty();
        account.Dates.Should().BeEmpty();
        account.Schedules.Should().BeEmpty();
        account.Transactions.Should().BeEmpty();
        account.Instalments.Should().BeEmpty();
    }

    [Fact]
    public void GetPositionAmount_ExistingPosition_ReturnsAmount()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");
        account.Positions["CurrentBalance"] = new Position { Amount = 1000m };

        account.GetPositionAmount("CurrentBalance").Should().Be(1000m);
    }

    [Fact]
    public void GetPositionAmount_NonExistingPosition_ReturnsZero()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");

        account.GetPositionAmount("NonExisting").Should().Be(0m);
    }

    [Fact]
    public void GetProperty_ExistingProperty_ReturnsValue()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");
        account.Properties["InterestRate"] = 0.05m;

        account.GetProperty("InterestRate").Should().Be(0.05m);
    }

    [Fact]
    public void GetProperty_NonExistingProperty_ReturnsNull()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");

        account.GetProperty("NonExisting").Should().BeNull();
    }

    [Fact]
    public void GetDate_ExistingDate_ReturnsValue()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");
        var maturityDate = new DateOnly(2025, 1, 1);
        account.Dates["MaturityDate"] = maturityDate;

        account.GetDate("MaturityDate").Should().Be(maturityDate);
    }

    [Fact]
    public void GetDate_NonExistingDate_ReturnsNull()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");

        account.GetDate("NonExisting").Should().BeNull();
    }

    [Fact]
    public void AddTransaction_UpdatesPosition_Credit()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");
        account.Positions["Balance"] = new Position();

        var balancePosition = new PositionType("Balance", "Balance");
        var transactionType = new TransactionType("Deposit", "Deposit", false);
        transactionType.AddPositionRule(TransactionOperation.Credit, balancePosition);

        var transaction = new Transaction(
            actionDate: new DateOnly(2024, 1, 15),
            valueDate: new DateOnly(2024, 1, 15),
            transactionType: "Deposit",
            amount: 500m,
            systemGenerated: false);

        var updatedPositions = account.AddTransaction(transaction, transactionType);

        updatedPositions["Balance"].Should().Be(500m);
        account.Positions["Balance"].Amount.Should().Be(500m);
        account.Transactions.Should().HaveCount(1);
    }

    [Fact]
    public void AddTransaction_UpdatesPosition_Debit()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "SAVINGS");
        account.Positions["Balance"] = new Position { Amount = 1000m };

        var balancePosition = new PositionType("Balance", "Balance");
        var transactionType = new TransactionType("Withdrawal", "Withdrawal", false);
        transactionType.AddPositionRule(TransactionOperation.Debit, balancePosition);

        var transaction = new Transaction(
            actionDate: new DateOnly(2024, 1, 15),
            valueDate: new DateOnly(2024, 1, 15),
            transactionType: "Withdrawal",
            amount: 300m,
            systemGenerated: false);

        var updatedPositions = account.AddTransaction(transaction, transactionType);

        updatedPositions["Balance"].Should().Be(700m);
    }

    [Fact]
    public void AddTransaction_UpdatesMultiplePositions()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "LOAN");
        account.Positions["Principal"] = new Position { Amount = 10000m };
        account.Positions["TotalDebits"] = new Position();

        var principalPosition = new PositionType("Principal", "Principal Balance");
        var totalDebitsPosition = new PositionType("TotalDebits", "Total Debits");
        var transactionType = new TransactionType("Repayment", "Loan Repayment", false);
        transactionType.AddPositionRule(TransactionOperation.Debit, principalPosition);
        transactionType.AddPositionRule(TransactionOperation.Credit, totalDebitsPosition);

        var transaction = new Transaction(
            actionDate: new DateOnly(2024, 1, 15),
            valueDate: new DateOnly(2024, 1, 15),
            transactionType: "Repayment",
            amount: 500m,
            systemGenerated: false);

        var updatedPositions = account.AddTransaction(transaction, transactionType);

        updatedPositions["Principal"].Should().Be(9500m);
        updatedPositions["TotalDebits"].Should().Be(500m);
    }

    [Fact]
    public void ApplyCalculatedInstalment_SetsNonFixedInstalments()
    {
        var account = new Account(new DateOnly(2024, 1, 1), "LOAN");
        account.Instalments["2024-01-01"] = new Instalment(0m, false);
        account.Instalments["2024-02-01"] = new Instalment(0m, false);
        account.Instalments["2024-03-01"] = new Instalment(500m, true); // Fixed

        account.ApplyCalculatedInstalment(333.33m);

        account.Instalments["2024-01-01"].Amount.Should().Be(333.33m);
        account.Instalments["2024-02-01"].Amount.Should().Be(333.33m);
        account.Instalments["2024-03-01"].Amount.Should().Be(500m); // Unchanged
    }

    [Fact]
    public void Evaluate_NumericLiteral_ReturnsDecimal()
    {
        var locals = new Dictionary<string, object?>();

        var result = Account.Evaluate("100", locals);

        result.Should().Be(100m);
    }

    [Fact]
    public void Evaluate_LocalVariable_ReturnsValue()
    {
        var locals = new Dictionary<string, object?>
        {
            ["testValue"] = new DateOnly(2024, 1, 1)
        };

        var result = Account.Evaluate("testValue", locals);

        result.Should().Be(new DateOnly(2024, 1, 1));
    }

    [Fact]
    public void Evaluate_AccountStartDate_ReturnsStartDate()
    {
        var account = new Account(new DateOnly(2024, 6, 15), "TEST");

        var locals = new Dictionary<string, object?>
        {
            ["account"] = account
        };

        // New syntax: startDate directly
        var result = Account.Evaluate("startDate", locals);

        // Returns DateTime (for Flee compatibility), convert to DateOnly for comparison
        result.Should().BeOfType<DateTime>();
        DateOnly.FromDateTime((DateTime)result!).Should().Be(new DateOnly(2024, 6, 15));
    }
}
