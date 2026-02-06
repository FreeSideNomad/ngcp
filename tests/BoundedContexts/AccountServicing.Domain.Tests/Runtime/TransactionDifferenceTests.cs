using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class TransactionDifferenceTests
{
    [Fact]
    public void TransactionDifference_Creation_SetsProperties()
    {
        var valueDate = new DateOnly(2024, 1, 15);

        var diff = new TransactionDifference(
            valueDate,
            "fee",
            -100m);

        diff.ValueDate.Should().Be(valueDate);
        diff.TransactionType.Should().Be("fee");
        diff.Amount.Should().Be(-100m);
        diff.Original.Should().BeEmpty();
        diff.New.Should().BeEmpty();
    }

    [Fact]
    public void TransactionDifference_WithTransactionLists_SetsLists()
    {
        var valueDate = new DateOnly(2024, 1, 15);
        var originalTx = new Transaction(
            new DateOnly(2024, 1, 15),
            valueDate,
            "fee",
            100m,
            true);
        var original = new List<Transaction> { originalTx };

        var diff = new TransactionDifference(
            valueDate,
            "fee",
            -100m,
            original,
            null);

        diff.Original.Should().HaveCount(1);
        diff.New.Should().BeEmpty();
    }
}
