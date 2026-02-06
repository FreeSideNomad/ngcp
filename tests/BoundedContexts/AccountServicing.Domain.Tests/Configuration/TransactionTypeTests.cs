using AccountServicing.Domain.Configuration;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Configuration;

public class TransactionTypeTests
{
    [Fact]
    public void TransactionType_Creation_SetsProperties()
    {
        var transactionType = new TransactionType("Deposit", "Deposit Transaction");

        transactionType.Name.Should().Be("Deposit");
        transactionType.Label.Should().Be("Deposit Transaction");
        transactionType.MaximumPrecision.Should().BeFalse();
        transactionType.PositionRules.Should().BeEmpty();
    }

    [Fact]
    public void TransactionType_WithMaximumPrecision_SetsFlag()
    {
        var transactionType = new TransactionType("InterestAccrual", "Interest Accrual", maximumPrecision: true);

        transactionType.MaximumPrecision.Should().BeTrue();
    }

    [Fact]
    public void AddPositionRule_AddsRuleToCollection()
    {
        var transactionType = new TransactionType("Deposit", "Deposit");
        var positionType = new PositionType("CurrentBalance", "Current Balance");

        transactionType.AddPositionRule(TransactionOperation.Credit, positionType);

        transactionType.PositionRules.Should().HaveCount(1);
        transactionType.PositionRules[0].Operation.Should().Be(TransactionOperation.Credit);
        transactionType.PositionRules[0].PositionTypeName.Should().Be("CurrentBalance");
    }

    [Fact]
    public void AddPositionRule_IsChainable()
    {
        var currentBalance = new PositionType("CurrentBalance", "Current Balance");
        var totalCredits = new PositionType("TotalCredits", "Total Credits");

        var transactionType = new TransactionType("Deposit", "Deposit")
            .AddPositionRule(TransactionOperation.Credit, currentBalance)
            .AddPositionRule(TransactionOperation.Credit, totalCredits);

        transactionType.PositionRules.Should().HaveCount(2);
    }

    [Fact]
    public void AddPositionRule_MultipleOperations_AllAdded()
    {
        var principal = new PositionType("Principal", "Principal");
        var interest = new PositionType("Interest", "Interest");
        var total = new PositionType("Total", "Total");

        var transactionType = new TransactionType("Payment", "Loan Payment")
            .AddPositionRule(TransactionOperation.Debit, principal)
            .AddPositionRule(TransactionOperation.Debit, interest)
            .AddPositionRule(TransactionOperation.Credit, total);

        transactionType.PositionRules.Should().HaveCount(3);
        transactionType.PositionRules.Where(r => r.Operation == TransactionOperation.Debit).Should().HaveCount(2);
        transactionType.PositionRules.Where(r => r.Operation == TransactionOperation.Credit).Should().HaveCount(1);
    }
}
