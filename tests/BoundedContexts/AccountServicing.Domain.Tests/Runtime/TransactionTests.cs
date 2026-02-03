using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Primitives;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class TransactionTests
{
    private static (Account Account, AccountType AccountType) CreateAccountWithType()
    {
        var principalPosition = new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Liability);
        var interestPosition = new PositionType("INTEREST", "Interest Accrued", PositionCategory.Liability);

        var depositRules = new[]
        {
            new TransactionRule("PRINCIPAL", TransactionRuleType.Credit)
        };
        var depositTx = new TransactionType("DEPOSIT", "Deposit", TransactionCategory.Deposit, depositRules);

        var accountType = new AccountType(
            "SAVINGS",
            "Savings Account",
            "Standard savings account",
            isActive: true,
            positionTypes: [principalPosition, interestPosition],
            transactionTypes: [depositTx]);

        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        return (account, accountType);
    }

    [Fact]
    public void Transaction_HasCorrectInitialState()
    {
        var (account, accountType) = CreateAccountWithType();

        var transaction = account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15),
            "REF001",
            "Test deposit");

        transaction.TransactionTypeCode.Should().Be("DEPOSIT");
        transaction.Amount.Amount.Should().Be(1000m);
        transaction.Amount.Currency.Should().Be("USD");
        transaction.ValueDate.Should().Be(new DateOnly(2024, 1, 15));
        transaction.BookingDate.Should().Be(new DateOnly(2024, 1, 15));
        transaction.Reference.Should().Be("REF001");
        transaction.Narrative.Should().Be("Test deposit");
        transaction.Status.Should().Be(TransactionStatus.Posted);
        transaction.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Transaction_GeneratesEntries()
    {
        var (account, accountType) = CreateAccountWithType();

        var transaction = account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        transaction.Entries.Should().HaveCount(1);
        var entry = transaction.Entries[0];
        entry.PositionTypeCode.Should().Be("PRINCIPAL");
        entry.EntryType.Should().Be(EntryType.Credit);
        entry.Amount.Amount.Should().Be(1000m);
        entry.ValueDate.Should().Be(new DateOnly(2024, 1, 15));
    }

    [Fact]
    public void TransactionWithMultipleRules_GeneratesMultipleEntries()
    {
        var principalPosition = new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Asset);
        var interestPosition = new PositionType("INTEREST", "Interest Revenue", PositionCategory.Revenue);

        var interestCapitalizationRules = new[]
        {
            new TransactionRule("PRINCIPAL", TransactionRuleType.Debit),
            new TransactionRule("INTEREST", TransactionRuleType.Credit)
        };
        var interestCapTx = new TransactionType("INTEREST_CAP", "Interest Capitalization",
            TransactionCategory.Interest, interestCapitalizationRules);

        var accountType = new AccountType(
            "LOAN",
            "Term Loan",
            "Standard loan",
            isActive: true,
            positionTypes: [principalPosition, interestPosition],
            transactionTypes: [interestCapTx]);

        var account = Account.Create(accountType, "LOAN001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        var transaction = account.PostTransaction(
            interestCapTx,
            new Money(50m, "USD"),
            new DateOnly(2024, 2, 15),
            new DateOnly(2024, 2, 15));

        transaction.Entries.Should().HaveCount(2);
        transaction.Entries.Should().Contain(e => e.PositionTypeCode == "PRINCIPAL" && e.EntryType == EntryType.Debit);
        transaction.Entries.Should().Contain(e => e.PositionTypeCode == "INTEREST" && e.EntryType == EntryType.Credit);
    }

    [Fact]
    public void ReversedTransaction_HasCorrectStatus()
    {
        var (account, accountType) = CreateAccountWithType();

        var original = account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        var reversal = account.ReverseTransaction(
            original,
            accountType.GetTransactionType("DEPOSIT")!,
            new DateOnly(2024, 1, 16),
            new DateOnly(2024, 1, 16));

        original.Status.Should().Be(TransactionStatus.Reversed);
        original.ReversedByTransactionId.Should().Be(reversal.Id);

        reversal.Status.Should().Be(TransactionStatus.Posted);
        reversal.ReversedTransactionId.Should().Be(original.Id);
    }

    [Fact]
    public void ReversedTransaction_GeneratesOppositeEntries()
    {
        var (account, accountType) = CreateAccountWithType();

        var original = account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        var originalEntry = original.Entries[0];

        var reversal = account.ReverseTransaction(
            original,
            accountType.GetTransactionType("DEPOSIT")!,
            new DateOnly(2024, 1, 16),
            new DateOnly(2024, 1, 16));

        var reversalEntry = reversal.Entries[0];

        // Original was credit, reversal should be debit
        originalEntry.EntryType.Should().Be(EntryType.Credit);
        reversalEntry.EntryType.Should().Be(EntryType.Debit);
        reversalEntry.Amount.Amount.Should().Be(originalEntry.Amount.Amount);
    }

    [Fact]
    public void Transaction_CannotBeReversedTwice()
    {
        var (account, accountType) = CreateAccountWithType();

        var original = account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        account.ReverseTransaction(
            original,
            accountType.GetTransactionType("DEPOSIT")!,
            new DateOnly(2024, 1, 16),
            new DateOnly(2024, 1, 16));

        var act = () => account.ReverseTransaction(
            original,
            accountType.GetTransactionType("DEPOSIT")!,
            new DateOnly(2024, 1, 17),
            new DateOnly(2024, 1, 17));

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot reverse*Reversed*");
    }
}
