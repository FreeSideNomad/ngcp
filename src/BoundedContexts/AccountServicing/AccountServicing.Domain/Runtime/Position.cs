using AccountServicing.Domain.Primitives;
using NGCP.SharedKernel.Abstractions;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Represents a position (balance container) on an account at runtime.
/// Positions accumulate the effects of transactions over time.
/// This is the operational-level instance of a PositionType.
/// </summary>
public sealed class Position : IEntity
{
    private readonly List<TransactionEntry> _entries = [];

    /// <summary>
    /// Unique identifier for this position.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// The account this position belongs to.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <summary>
    /// Code of the position type from configuration.
    /// </summary>
    public string PositionTypeCode { get; private set; }

    /// <summary>
    /// Current balance of the position.
    /// </summary>
    public Money Balance { get; private set; }

    /// <summary>
    /// Transaction entries that affected this position.
    /// </summary>
    public IReadOnlyList<TransactionEntry> Entries => _entries.AsReadOnly();

    private Position()
    {
        // For ORM/serialization
        PositionTypeCode = string.Empty;
    }

    internal Position(Guid accountId, string positionTypeCode, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(positionTypeCode, nameof(positionTypeCode));
        ArgumentException.ThrowIfNullOrWhiteSpace(currency, nameof(currency));

        Id = Guid.NewGuid();
        AccountId = accountId;
        PositionTypeCode = positionTypeCode;
        Balance = Money.Zero(currency);
    }

    /// <summary>
    /// Posts a debit entry to this position, increasing the balance.
    /// </summary>
    internal TransactionEntry PostDebit(Guid transactionId, Money amount, DateOnly valueDate)
    {
        ValidateCurrency(amount);

        var entry = new TransactionEntry(
            transactionId,
            Id,
            PositionTypeCode,
            amount,
            EntryType.Debit,
            valueDate);

        _entries.Add(entry);
        Balance += amount;

        return entry;
    }

    /// <summary>
    /// Posts a credit entry to this position, decreasing the balance.
    /// </summary>
    internal TransactionEntry PostCredit(Guid transactionId, Money amount, DateOnly valueDate)
    {
        ValidateCurrency(amount);

        var entry = new TransactionEntry(
            transactionId,
            Id,
            PositionTypeCode,
            amount,
            EntryType.Credit,
            valueDate);

        _entries.Add(entry);
        Balance -= amount;

        return entry;
    }

    /// <summary>
    /// Gets the balance as of a specific date.
    /// </summary>
    public Money GetBalanceAsOf(DateOnly date)
    {
        var runningBalance = Money.Zero(Balance.Currency);

        foreach (var entry in _entries.Where(e => e.ValueDate <= date).OrderBy(e => e.ValueDate))
        {
            runningBalance = entry.EntryType == EntryType.Debit
                ? runningBalance + entry.Amount
                : runningBalance - entry.Amount;
        }

        return runningBalance;
    }

    private void ValidateCurrency(Money amount)
    {
        if (amount.Currency != Balance.Currency)
        {
            throw new InvalidOperationException(
                $"Cannot post {amount.Currency} to position with currency {Balance.Currency}");
        }
    }
}
