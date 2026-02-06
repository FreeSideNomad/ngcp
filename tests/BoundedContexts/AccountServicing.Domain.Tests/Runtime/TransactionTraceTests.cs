using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class TransactionTraceTests
{
    [Fact]
    public void TransactionTrace_Creation_SetsProperties()
    {
        var transaction = new Transaction(
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15),
            "Deposit",
            1000m,
            false);
        var positions = new Dictionary<string, decimal>
        {
            ["Balance"] = 1000m
        };

        var trace = new TransactionTrace(transaction, positions);

        trace.Transaction.Should().BeSameAs(transaction);
        trace.Positions.Should().BeSameAs(positions);
    }

    [Fact]
    public void ToString_FormatsCorrectly()
    {
        var transaction = new Transaction(
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15),
            "Deposit",
            1000m,
            false);
        var positions = new Dictionary<string, decimal>
        {
            ["Balance"] = 1000m
        };

        var trace = new TransactionTrace(transaction, positions);

        var result = trace.ToString();

        result.Should().Contain("2024-01-15");
        result.Should().Contain("Deposit");
        result.Should().Contain("1000");
        result.Should().Contain("Balance=1000");
    }

    [Fact]
    public void ToString_MultiplePositions_FormatsAll()
    {
        var transaction = new Transaction(
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 15),
            "Repayment",
            500m,
            true);
        var positions = new Dictionary<string, decimal>
        {
            ["Principal"] = 9500m,
            ["TotalPayments"] = 500m
        };

        var trace = new TransactionTrace(transaction, positions);

        var result = trace.ToString();

        result.Should().Contain("Principal=9500");
        result.Should().Contain("TotalPayments=500");
    }
}
