using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class AccountValuationTests
{
    [Fact]
    public void AccountValuation_Creation_SetsProperties()
    {
        var accountType = CreateSimpleAccountType();
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        var actionDate = new DateOnly(2024, 12, 31);

        var valuation = new AccountValuation(account, accountType, actionDate);

        valuation.Account.Should().BeSameAs(account);
        valuation.AccountType.Should().BeSameAs(accountType);
        valuation.ActionDate.Should().Be(actionDate);
        valuation.Trace.Should().BeFalse();
    }

    [Fact]
    public void AccountValuation_WithTrace_EnablesTracing()
    {
        var accountType = CreateSimpleAccountType();
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 12, 31), trace: true);

        valuation.Trace.Should().BeTrue();
        valuation.TraceList.Should().BeEmpty();
    }

    [Fact]
    public void InitAccount_ResetsPositionsAndTransactions()
    {
        var accountType = CreateSimpleAccountType();
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["Balance"] = new Position { Amount = 1000m };
        account.Transactions.Add(new Transaction(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 1),
            "Deposit",
            1000m,
            false));

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 12, 31));
        valuation.InitAccount();

        account.Positions["Balance"].Amount.Should().Be(0m);
        account.Transactions.Should().BeEmpty();
    }

    [Fact]
    public void GroupByDate_GroupsTransactionsByValueDate()
    {
        var transactions = new List<ExternalTransaction>
        {
            new("Deposit", 100m, new DateOnly(2024, 1, 1)),
            new("Deposit", 200m, new DateOnly(2024, 1, 1)),
            new("Withdrawal", 50m, new DateOnly(2024, 1, 15)),
        };

        var grouped = AccountValuation.GroupByDate(transactions);

        grouped.Should().HaveCount(2);
        grouped[new DateOnly(2024, 1, 1)].Should().HaveCount(2);
        grouped[new DateOnly(2024, 1, 15)].Should().HaveCount(1);
    }

    [Fact]
    public void GroupByDate_EmptyList_ReturnsEmptyDictionary()
    {
        var transactions = new List<ExternalTransaction>();

        var grouped = AccountValuation.GroupByDate(transactions);

        grouped.Should().BeEmpty();
    }

    [Fact]
    public void ValuationDifference_IdenticalTransactions_ReturnsEmpty()
    {
        var transactions = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 1), "Deposit", 100m, false)
        };

        var diff = AccountValuation.ValuationDifference(transactions, transactions);

        diff.Should().BeEmpty();
    }

    [Fact]
    public void ValuationDifference_DifferentAmounts_ReturnsDifference()
    {
        var original = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 1), "fee", 100m, true)
        };

        var newTx = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 1), "fee", 50m, true)
        };

        var diff = AccountValuation.ValuationDifference(original, newTx);

        diff.Should().HaveCount(1);
        diff[new DateOnly(2024, 1, 1)].Should().HaveCount(1);
        diff[new DateOnly(2024, 1, 1)][0].Amount.Should().Be(-50m);
        diff[new DateOnly(2024, 1, 1)][0].TransactionType.Should().Be("fee");
    }

    [Fact]
    public void ValuationDifference_TransactionRemoved_ReturnsNegativeDifference()
    {
        var original = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 1), "fee", 100m, true)
        };

        var newTx = new List<Transaction>();

        var diff = AccountValuation.ValuationDifference(original, newTx);

        diff.Should().HaveCount(1);
        diff[new DateOnly(2024, 1, 1)][0].Amount.Should().Be(-100m);
        diff[new DateOnly(2024, 1, 1)][0].Original.Should().HaveCount(1);
        diff[new DateOnly(2024, 1, 1)][0].New.Should().BeEmpty();
    }

    [Fact]
    public void ValuationDifference_TransactionAdded_ReturnsPositiveDifference()
    {
        var original = new List<Transaction>();

        var newTx = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 1), "fee", 100m, true)
        };

        var diff = AccountValuation.ValuationDifference(original, newTx);

        diff.Should().HaveCount(1);
        diff[new DateOnly(2024, 1, 1)][0].Amount.Should().Be(100m);
        diff[new DateOnly(2024, 1, 1)][0].Original.Should().BeEmpty();
        diff[new DateOnly(2024, 1, 1)][0].New.Should().HaveCount(1);
    }

    [Fact]
    public void ValuationDifference_MultipleDates_GroupsByDate()
    {
        var original = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 31), "fee", 100m, true),
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 2, 28), "fee", 100m, true)
        };

        var newTx = new List<Transaction>
        {
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 31), "fee", 0m, true),
            new(new DateOnly(2024, 1, 1), new DateOnly(2024, 2, 28), "fee", 0m, true)
        };

        var diff = AccountValuation.ValuationDifference(original, newTx);

        diff.Should().HaveCount(2);
        diff.Keys.Should().Contain(new DateOnly(2024, 1, 31));
        diff.Keys.Should().Contain(new DateOnly(2024, 2, 28));
    }

    [Fact]
    public void ProcessExternalTransactions_AppliesTransactions()
    {
        var accountType = CreateSimpleAccountType();
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["Balance"] = new Position();

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 12, 31));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("Deposit", 1000m, new DateOnly(2024, 1, 1))
        });

        valuation.ProcessExternalTransactions(new DateOnly(2024, 1, 1), externalTransactions);

        account.Positions["Balance"].Amount.Should().Be(1000m);
        account.Transactions.Should().HaveCount(1);
        account.Transactions[0].Amount.Should().Be(1000m);
        account.Transactions[0].SystemGenerated.Should().BeFalse();
    }

    [Fact]
    public void ProcessExternalTransactions_NoTransactionsOnDate_DoesNothing()
    {
        var accountType = CreateSimpleAccountType();
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["Balance"] = new Position();

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 12, 31));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("Deposit", 1000m, new DateOnly(2024, 1, 15))
        });

        valuation.ProcessExternalTransactions(new DateOnly(2024, 1, 1), externalTransactions);

        account.Transactions.Should().BeEmpty();
    }

    [Fact]
    public void Forecast_WithExternalTransactions_ProcessesTransactions()
    {
        var accountType = CreateSimpleAccountType();
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["Balance"] = new Position();

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 1, 10));

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("Deposit", 1000m, new DateOnly(2024, 1, 1)),
            new("Deposit", 500m, new DateOnly(2024, 1, 5))
        });

        valuation.Forecast(new DateOnly(2024, 1, 10), externalTransactions);

        account.Positions["Balance"].Amount.Should().Be(1500m);
        account.Transactions.Should().HaveCount(2);
    }

    [Fact]
    public void Forecast_WithTrace_RecordsTraceList()
    {
        var accountType = CreateSimpleAccountType();
        var account = new Account(new DateOnly(2024, 1, 1), accountType.Name);
        account.Positions["Balance"] = new Position();

        var valuation = new AccountValuation(account, accountType, new DateOnly(2024, 1, 5), trace: true);

        var externalTransactions = AccountValuation.GroupByDate(new List<ExternalTransaction>
        {
            new("Deposit", 1000m, new DateOnly(2024, 1, 1))
        });

        valuation.Forecast(new DateOnly(2024, 1, 5), externalTransactions);

        valuation.TraceList.Should().NotBeEmpty();
        valuation.TraceList[0].Transaction.Amount.Should().Be(1000m);
        valuation.TraceList[0].Positions.Should().ContainKey("Balance");
    }

    private static AccountType CreateSimpleAccountType()
    {
        var accountType = new AccountType("SimpleAccount", "Simple Account");

        var balance = accountType.AddPositionType("Balance", "Current Balance");

        accountType.AddTransactionType("Deposit", "Deposit")
            .AddPositionRule(TransactionOperation.Credit, balance);

        accountType.AddTransactionType("Withdrawal", "Withdrawal")
            .AddPositionRule(TransactionOperation.Debit, balance);

        return accountType;
    }
}
