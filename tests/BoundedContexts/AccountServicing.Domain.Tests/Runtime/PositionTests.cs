using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class PositionTests
{
    [Fact]
    public void Position_DefaultAmount_IsZero()
    {
        var position = new Position();

        position.Amount.Should().Be(0m);
    }

    [Fact]
    public void ApplyOperation_Credit_AddsAmount()
    {
        var position = new Position();

        position.ApplyOperation(TransactionOperation.Credit, 100m);

        position.Amount.Should().Be(100m);
    }

    [Fact]
    public void ApplyOperation_MultipleCredits_AccumulatesAmount()
    {
        var position = new Position();

        position.ApplyOperation(TransactionOperation.Credit, 100m);
        position.ApplyOperation(TransactionOperation.Credit, 50m);

        position.Amount.Should().Be(150m);
    }

    [Fact]
    public void ApplyOperation_Debit_SubtractsAmount()
    {
        var position = new Position { Amount = 200m };

        position.ApplyOperation(TransactionOperation.Debit, 50m);

        position.Amount.Should().Be(150m);
    }

    [Fact]
    public void ApplyOperation_Debit_CanGoNegative()
    {
        var position = new Position();

        position.ApplyOperation(TransactionOperation.Debit, 100m);

        position.Amount.Should().Be(-100m);
    }

    [Fact]
    public void ApplyOperation_Set_ReplacesAmount()
    {
        var position = new Position { Amount = 500m };

        position.ApplyOperation(TransactionOperation.Set, 100m);

        position.Amount.Should().Be(100m);
    }

    [Fact]
    public void ApplyOperation_Set_CanSetToZero()
    {
        var position = new Position { Amount = 500m };

        position.ApplyOperation(TransactionOperation.Set, 0m);

        position.Amount.Should().Be(0m);
    }

    [Fact]
    public void Copy_CreatesIndependentCopy()
    {
        var original = new Position { Amount = 100m };

        var copy = original.Copy();
        copy.Amount = 200m;

        original.Amount.Should().Be(100m);
        copy.Amount.Should().Be(200m);
    }

    [Fact]
    public void ApplyOperation_CreditAndDebit_CalculatesCorrectBalance()
    {
        var position = new Position();

        position.ApplyOperation(TransactionOperation.Credit, 1000m);
        position.ApplyOperation(TransactionOperation.Debit, 250m);
        position.ApplyOperation(TransactionOperation.Credit, 50m);

        position.Amount.Should().Be(800m);
    }
}
