using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Primitives;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class AccountTests
{
    private static AccountType CreateSavingsAccountType()
    {
        var principalPosition = new PositionType("PRINCIPAL", "Principal Balance", PositionCategory.Liability);
        var interestAccruedPosition = new PositionType("INTEREST_ACCRUED", "Interest Accrued", PositionCategory.Liability);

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

        var openDateType = new DateType("OpenDate", "Account Open Date", true);
        var maturityDateType = new DateType("MaturityDate", "Maturity Date", false);

        var interestRateProperty = new PropertyType("InterestRate", "Interest Rate", PropertyDataType.Number);

        return new AccountType(
            "SAVINGS",
            "Savings Account",
            "Standard savings account",
            isActive: true,
            positionTypes: [principalPosition, interestAccruedPosition],
            transactionTypes: [depositTx, withdrawalTx],
            dateTypes: [openDateType, maturityDateType],
            propertyTypes: [interestRateProperty]);
    }

    [Fact]
    public void Create_InitializesAccountFromConfiguration()
    {
        var accountType = CreateSavingsAccountType();

        var account = Account.Create(
            accountType,
            "ACC001",
            "USD",
            new DateOnly(2024, 1, 15),
            "CUST001");

        account.AccountNumber.Should().Be("ACC001");
        account.AccountTypeCode.Should().Be("SAVINGS");
        account.Currency.Should().Be("USD");
        account.OpenDate.Should().Be(new DateOnly(2024, 1, 15));
        account.CustomerId.Should().Be("CUST001");
        account.Status.Should().Be(AccountStatus.Pending);
        account.Version.Should().Be(1);
    }

    [Fact]
    public void Create_InitializesPositionsFromConfiguration()
    {
        var accountType = CreateSavingsAccountType();

        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        account.Positions.Should().HaveCount(2);
        account.GetPosition("PRINCIPAL").Should().NotBeNull();
        account.GetPosition("INTEREST_ACCRUED").Should().NotBeNull();
        account.GetPosition("PRINCIPAL")!.Balance.Amount.Should().Be(0);
    }

    [Fact]
    public void Create_InitializesDatesFromConfiguration()
    {
        var accountType = CreateSavingsAccountType();

        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        account.Dates.Should().HaveCount(2);
        account.GetDate("OpenDate").Should().NotBeNull();
        account.GetDate("OpenDate")!.Value.Should().Be(new DateOnly(2024, 1, 15));
        account.GetDate("MaturityDate").Should().NotBeNull();
        account.GetDate("MaturityDate")!.Value.Should().BeNull();
    }

    [Fact]
    public void Create_InitializesPropertiesFromConfiguration()
    {
        var accountType = CreateSavingsAccountType();

        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        account.Properties.Should().HaveCount(1);
        account.GetProperty("InterestRate").Should().NotBeNull();
    }

    [Fact]
    public void Create_ThrowsWhenAccountTypeIsInactive()
    {
        var accountType = new AccountType("CLOSED", "Closed Product", "No longer offered", isActive: false);

        var act = () => Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*inactive*");
    }

    [Fact]
    public void Activate_ChangesStatusToActive()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        account.Activate();

        account.Status.Should().Be(AccountStatus.Active);
        account.Version.Should().Be(2);
    }

    [Fact]
    public void Activate_ThrowsWhenNotPending()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        var act = () => account.Activate();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot activate*");
    }

    [Fact]
    public void Suspend_ChangesStatusToSuspended()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        account.Suspend();

        account.Status.Should().Be(AccountStatus.Suspended);
    }

    [Fact]
    public void Reactivate_ChangesStatusToActive()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();
        account.Suspend();

        account.Reactivate();

        account.Status.Should().Be(AccountStatus.Active);
    }

    [Fact]
    public void Close_ChangesStatusToClosed()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        account.Close(new DateOnly(2024, 12, 31));

        account.Status.Should().Be(AccountStatus.Closed);
        account.CloseDate.Should().Be(new DateOnly(2024, 12, 31));
    }

    [Fact]
    public void Close_ThrowsWhenPositionsHaveBalance()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();
        account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(100m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        var act = () => account.Close(new DateOnly(2024, 12, 31));

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*non-zero*");
    }

    [Fact]
    public void PostTransaction_CreatesTransactionAndEntries()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        var transaction = account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15),
            "REF001",
            "Initial deposit");

        transaction.Should().NotBeNull();
        transaction.TransactionTypeCode.Should().Be("DEPOSIT");
        transaction.Amount.Amount.Should().Be(1000m);
        transaction.Status.Should().Be(TransactionStatus.Posted);
        transaction.Entries.Should().HaveCount(1);
        account.Transactions.Should().HaveCount(1);
    }

    [Fact]
    public void PostTransaction_UpdatesPositionBalance()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        var principalPosition = account.GetPosition("PRINCIPAL")!;
        principalPosition.Balance.Amount.Should().Be(-1000m); // Credit decreases (liability perspective)
    }

    [Fact]
    public void PostTransaction_ThrowsWhenAccountNotActive()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        var act = () => account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot post*Pending*");
    }

    [Fact]
    public void PostTransaction_ThrowsWhenCurrencyMismatch()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        var act = () => account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "EUR"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*currency*");
    }

    [Fact]
    public void ReverseTransaction_CreatesReversalWithOppositeEntries()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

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

        reversal.ReversedTransactionId.Should().Be(original.Id);
        original.ReversedByTransactionId.Should().Be(reversal.Id);
        original.Status.Should().Be(TransactionStatus.Reversed);

        var principalPosition = account.GetPosition("PRINCIPAL")!;
        principalPosition.Balance.Amount.Should().Be(0m); // Back to zero
    }

    [Fact]
    public void SetDate_UpdatesDateValue()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        account.SetDate("MaturityDate", new DateOnly(2025, 1, 15));

        account.GetDate("MaturityDate")!.Value.Should().Be(new DateOnly(2025, 1, 15));
    }

    [Fact]
    public void SetDate_ThrowsWhenDateTypeNotFound()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        var act = () => account.SetDate("INVALID", new DateOnly(2025, 1, 15));

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*not found*");
    }

    [Fact]
    public void SetProperty_UpdatesPropertyValue()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        account.SetProperty("InterestRate", "0.05");

        account.GetProperty("InterestRate")!.GetNumberValue().Should().Be(0.05m);
    }

    [Fact]
    public void ScheduleEvent_CreatesScheduledEvent()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));

        var scheduledEvent = account.ScheduleEvent("INTEREST_PAYMENT", new DateOnly(2024, 2, 15));

        scheduledEvent.ScheduleTypeCode.Should().Be("INTEREST_PAYMENT");
        scheduledEvent.ScheduledDate.Should().Be(new DateOnly(2024, 2, 15));
        scheduledEvent.Status.Should().Be(ScheduledEventStatus.Pending);
        account.ScheduledEvents.Should().HaveCount(1);
    }

    [Fact]
    public void GetPendingEvents_ReturnsPendingEventsInRange()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.ScheduleEvent("INTEREST_PAYMENT", new DateOnly(2024, 2, 15));
        account.ScheduleEvent("INTEREST_PAYMENT", new DateOnly(2024, 3, 15));
        account.ScheduleEvent("INTEREST_PAYMENT", new DateOnly(2024, 4, 15));

        var events = account.GetPendingEvents(new DateOnly(2024, 2, 1), new DateOnly(2024, 3, 31)).ToList();

        events.Should().HaveCount(2);
    }

    [Fact]
    public void GetTotalBalance_ReturnsSumOfAllPositions()
    {
        var accountType = CreateSavingsAccountType();
        var account = Account.Create(accountType, "ACC001", "USD", new DateOnly(2024, 1, 15));
        account.Activate();

        account.PostTransaction(
            accountType.GetTransactionType("DEPOSIT")!,
            new Money(1000m, "USD"),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15));

        var total = account.GetTotalBalance();

        total.Currency.Should().Be("USD");
        total.Amount.Should().Be(-1000m); // Liability perspective
    }
}
