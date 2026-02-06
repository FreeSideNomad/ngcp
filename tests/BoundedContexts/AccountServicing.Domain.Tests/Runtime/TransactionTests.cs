using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class TransactionTests
{
    [Fact]
    public void Transaction_Creation_SetsProperties()
    {
        var actionDate = new DateOnly(2024, 1, 15);
        var valueDate = new DateOnly(2024, 1, 16);

        var transaction = new Transaction(
            actionDate: actionDate,
            valueDate: valueDate,
            transactionType: "Deposit",
            amount: 1000m,
            systemGenerated: false);

        transaction.ActionDate.Should().Be(actionDate);
        transaction.ValueDate.Should().Be(valueDate);
        transaction.TransactionType.Should().Be("Deposit");
        transaction.Amount.Should().Be(1000m);
        transaction.SystemGenerated.Should().BeFalse();
    }

    [Fact]
    public void Transaction_SystemGenerated_CanBeTrue()
    {
        var transaction = new Transaction(
            actionDate: new DateOnly(2024, 1, 15),
            valueDate: new DateOnly(2024, 1, 15),
            transactionType: "InterestAccrual",
            amount: 25.50m,
            systemGenerated: true);

        transaction.SystemGenerated.Should().BeTrue();
    }

    [Fact]
    public void ToExternalTransaction_ConvertsCorrectly()
    {
        var actionDate = new DateOnly(2024, 1, 15);
        var valueDate = new DateOnly(2024, 1, 16);

        var transaction = new Transaction(
            actionDate: actionDate,
            valueDate: valueDate,
            transactionType: "Deposit",
            amount: 1000m,
            systemGenerated: false);

        var external = transaction.ToExternalTransaction();

        external.TransactionTypeName.Should().Be("Deposit");
        external.Amount.Should().Be(1000m);
        external.ValueDate.Should().Be(valueDate);
    }

    [Fact]
    public void ToExternalTransaction_DoesNotIncludeActionDate()
    {
        var actionDate = new DateOnly(2024, 1, 15);
        var valueDate = new DateOnly(2024, 1, 16);

        var transaction = new Transaction(
            actionDate: actionDate,
            valueDate: valueDate,
            transactionType: "Transfer",
            amount: 500m,
            systemGenerated: false);

        var external = transaction.ToExternalTransaction();

        external.ValueDate.Should().Be(valueDate);
        external.ValueDate.Should().NotBe(actionDate);
    }

    [Fact]
    public void Transaction_HandlesZeroAmount()
    {
        var transaction = new Transaction(
            actionDate: new DateOnly(2024, 1, 15),
            valueDate: new DateOnly(2024, 1, 15),
            transactionType: "ZeroTransaction",
            amount: 0m,
            systemGenerated: true);

        transaction.Amount.Should().Be(0m);
    }

    [Fact]
    public void Transaction_HandlesNegativeAmount()
    {
        var transaction = new Transaction(
            actionDate: new DateOnly(2024, 1, 15),
            valueDate: new DateOnly(2024, 1, 15),
            transactionType: "Reversal",
            amount: -500m,
            systemGenerated: false);

        transaction.Amount.Should().Be(-500m);
    }
}
