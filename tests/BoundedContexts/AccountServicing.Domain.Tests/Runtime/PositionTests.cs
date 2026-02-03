using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Primitives;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class PositionTests
{
    private static Account CreateActiveAccount()
    {
        var principalPosition = new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Liability);

        var depositRules = new[]
        {
            new TransactionRule("PRINCIPAL", TransactionRuleType.Credit)
        };
        var depositTx = new TransactionType("DEPOSIT", "Deposit", TransactionCategory.Deposit, depositRules);

        var withdrawalRules = new[]
        {
            new TransactionRule("PRINCIPAL", TransactionRuleType.Debit)
        };
        var withdrawalTx = new TransactionType("WITHDRAWAL", "Withdrawal", TransactionCategory.Withdrawal, withdrawalRules);

        var accountType = new AccountType(
            "SAVINGS",
            "Savings Account",
            "Standard savings account",
            isActive: true,
            positionTypes: [principalPosition],
            transactionTypes: [depositTx, withdrawalTx]);

        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();
        return account;
    }

    [Fact]
    public void Position_InitializesWithZeroBalance()
    {
        var account = CreateActiveAccount();
        var position = account.GetPosition("PRINCIPAL")!;

        position.Balance.Amount.Should().Be(0m);
        position.Balance.Currency.Should().Be("USD");
        position.Entries.Should().BeEmpty();
    }

    [Fact]
    public void PostDebit_IncreasesBalance()
    {
        var account = CreateActiveAccount();
        var accountType = new AccountType(
            "SAVINGS",
            "Savings Account",
            "Standard savings account",
            isActive: true,
            positionTypes: [new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Liability)],
            transactionTypes: [new TransactionType("WITHDRAWAL", "Withdrawal", TransactionCategory.Withdrawal,
                [new TransactionRule("PRINCIPAL", TransactionRuleType.Debit)])]);

        var transaction = account.PostTransaction(
            accountType.GetTransactionType("WITHDRAWAL")!,
            new Money(500m, "USD"),
            new DateOnly(2024, 1, 16),
            new DateOnly(2024, 1, 16));

        var position = account.GetPosition("PRINCIPAL")!;
        position.Balance.Amount.Should().Be(500m); // Debit increases
    }

    [Fact]
    public void PostCredit_DecreasesBalance()
    {
        var account = CreateActiveAccount();
        var accountType = new AccountType(
            "SAVINGS",
            "Savings Account",
            "Standard savings account",
            isActive: true,
            positionTypes: [new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Liability)],
            transactionTypes: [new TransactionType("DEPOSIT", "Deposit", TransactionCategory.Deposit,
                [new TransactionRule("PRINCIPAL", TransactionRuleType.Credit)])]);

        var transaction = account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        var position = account.GetPosition("PRINCIPAL")!;
        position.Balance.Amount.Should().Be(-1000m); // Credit decreases
    }

    [Fact]
    public void MultipleTransactions_AccumulateCorrectly()
    {
        var principalPosition = new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Liability);

        var depositTx = new TransactionType("DEPOSIT", "Deposit", TransactionCategory.Deposit,
            [new TransactionRule("PRINCIPAL", TransactionRuleType.Credit)]);
        var withdrawalTx = new TransactionType("WITHDRAWAL", "Withdrawal", TransactionCategory.Withdrawal,
            [new TransactionRule("PRINCIPAL", TransactionRuleType.Debit)]);

        var accountType = new AccountType(
            "SAVINGS", "Savings Account", "Standard savings account",
            isActive: true,
            positionTypes: [principalPosition],
            transactionTypes: [depositTx, withdrawalTx]);

        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        // Deposit 1000
        account.PostTransaction(depositTx, new Money(1000m, "USD"), new DateOnly(2024, 1, 15), new DateOnly(2024, 1, 15));
        // Deposit 500
        account.PostTransaction(depositTx, new Money(500m, "USD"), new DateOnly(2024, 1, 16), new DateOnly(2024, 1, 16));
        // Withdraw 200
        account.PostTransaction(withdrawalTx, new Money(200m, "USD"), new DateOnly(2024, 1, 17), new DateOnly(2024, 1, 17));

        var position = account.GetPosition("PRINCIPAL")!;
        position.Balance.Amount.Should().Be(-1300m); // -1000 - 500 + 200 = -1300
        position.Entries.Should().HaveCount(3);
    }

    [Fact]
    public void GetBalanceAsOf_ReturnsHistoricalBalance()
    {
        var principalPosition = new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Liability);

        var depositTx = new TransactionType("DEPOSIT", "Deposit", TransactionCategory.Deposit,
            [new TransactionRule("PRINCIPAL", TransactionRuleType.Credit)]);

        var accountType = new AccountType(
            "SAVINGS", "Savings Account", "Standard savings account",
            isActive: true,
            positionTypes: [principalPosition],
            transactionTypes: [depositTx]);

        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 1));
        account.Activate();

        account.PostTransaction(depositTx, new Money(1000m, "USD"), new DateOnly(2024, 1, 15), new DateOnly(2024, 1, 15));
        account.PostTransaction(depositTx, new Money(500m, "USD"), new DateOnly(2024, 2, 15), new DateOnly(2024, 2, 15));

        var position = account.GetPosition("PRINCIPAL")!;

        // Before any deposits
        position.GetBalanceAsOf(new DateOnly(2024, 1, 1)).Amount.Should().Be(0m);

        // After first deposit
        position.GetBalanceAsOf(new DateOnly(2024, 1, 31)).Amount.Should().Be(-1000m);

        // After both deposits
        position.GetBalanceAsOf(new DateOnly(2024, 2, 28)).Amount.Should().Be(-1500m);
    }
}
