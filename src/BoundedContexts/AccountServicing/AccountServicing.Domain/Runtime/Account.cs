using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Primitives;
using NGCP.SharedKernel.Abstractions;

namespace AccountServicing.Domain.Runtime;

/// <summary>
/// The main aggregate root for account servicing.
/// An Account is instantiated from an AccountType configuration
/// and maintains positions, transactions, dates, properties, and scheduled events.
/// </summary>
public sealed class Account : IEntity
{
    private readonly List<Position> _positions = [];
    private readonly List<Transaction> _transactions = [];
    private readonly List<AccountDate> _dates = [];
    private readonly List<AccountProperty> _properties = [];
    private readonly List<ScheduledEvent> _scheduledEvents = [];

    /// <summary>
    /// Unique identifier for this account.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Human-readable account number.
    /// </summary>
    public string AccountNumber { get; private set; }

    /// <summary>
    /// Code of the account type from configuration.
    /// </summary>
    public string AccountTypeCode { get; private set; }

    /// <summary>
    /// The currency of this account.
    /// </summary>
    public string Currency { get; private set; }

    /// <summary>
    /// Current status of the account.
    /// </summary>
    public AccountStatus Status { get; private set; }

    /// <summary>
    /// Date when the account was opened.
    /// </summary>
    public DateOnly OpenDate { get; private set; }

    /// <summary>
    /// Date when the account was closed, if applicable.
    /// </summary>
    public DateOnly? CloseDate { get; private set; }

    /// <summary>
    /// External customer identifier.
    /// </summary>
    public string? CustomerId { get; private set; }

    /// <summary>
    /// Timestamp when this account was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Timestamp when this account was last modified.
    /// </summary>
    public DateTimeOffset LastModifiedAt { get; private set; }

    /// <summary>
    /// Version for optimistic concurrency control.
    /// </summary>
    public int Version { get; private set; }

    /// <summary>
    /// Positions (balance containers) on this account.
    /// </summary>
    public IReadOnlyList<Position> Positions => _positions.AsReadOnly();

    /// <summary>
    /// Transactions posted to this account.
    /// </summary>
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    /// <summary>
    /// Named dates on this account.
    /// </summary>
    public IReadOnlyList<AccountDate> Dates => _dates.AsReadOnly();

    /// <summary>
    /// Custom properties on this account.
    /// </summary>
    public IReadOnlyList<AccountProperty> Properties => _properties.AsReadOnly();

    /// <summary>
    /// Scheduled events on this account.
    /// </summary>
    public IReadOnlyList<ScheduledEvent> ScheduledEvents => _scheduledEvents.AsReadOnly();

    private Account()
    {
        // For ORM/serialization
        AccountNumber = string.Empty;
        AccountTypeCode = string.Empty;
        Currency = string.Empty;
    }

    /// <summary>
    /// Creates a new account from configuration.
    /// </summary>
    public static Account Create(
        AccountType accountType,
        string accountNumber,
        string currency,
        DateOnly openDate,
        string? customerId = null)
    {
        ArgumentNullException.ThrowIfNull(accountType, nameof(accountType));
        ArgumentException.ThrowIfNullOrWhiteSpace(accountNumber, nameof(accountNumber));
        ArgumentException.ThrowIfNullOrWhiteSpace(currency, nameof(currency));

        if (!accountType.IsActive)
        {
            throw new InvalidOperationException(
                $"Cannot create account from inactive account type '{accountType.Code}'");
        }

        var account = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = accountNumber,
            AccountTypeCode = accountType.Code,
            Currency = currency,
            Status = AccountStatus.Pending,
            OpenDate = openDate,
            CustomerId = customerId,
            CreatedAt = DateTimeOffset.UtcNow,
            LastModifiedAt = DateTimeOffset.UtcNow,
            Version = 1
        };

        // Initialize positions from configuration
        foreach (var positionType in accountType.PositionTypes)
        {
            account._positions.Add(new Position(account.Id, positionType.Code, currency));
        }

        // Initialize dates from configuration
        foreach (var dateType in accountType.DateTypes)
        {
            DateOnly? initialValue = dateType.Code == "OpenDate" ? openDate : null;
            account._dates.Add(new AccountDate(account.Id, dateType.Code, initialValue));
        }

        // Initialize properties from configuration
        // Note: DefaultExpression evaluation will be added later via expression engine
        foreach (var propertyType in accountType.PropertyTypes)
        {
            account._properties.Add(new AccountProperty(
                account.Id,
                propertyType.Code,
                propertyType.DataType,
                propertyType.DefaultExpression));
        }

        return account;
    }

    /// <summary>
    /// Activates the account, making it operational.
    /// </summary>
    public void Activate()
    {
        if (Status != AccountStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Cannot activate account with status {Status}");
        }

        Status = AccountStatus.Active;
        Touch();
    }

    /// <summary>
    /// Suspends the account (temporary hold).
    /// </summary>
    public void Suspend()
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                $"Cannot suspend account with status {Status}");
        }

        Status = AccountStatus.Suspended;
        Touch();
    }

    /// <summary>
    /// Reactivates a suspended account.
    /// </summary>
    public void Reactivate()
    {
        if (Status != AccountStatus.Suspended && Status != AccountStatus.Dormant)
        {
            throw new InvalidOperationException(
                $"Cannot reactivate account with status {Status}");
        }

        Status = AccountStatus.Active;
        Touch();
    }

    /// <summary>
    /// Closes the account.
    /// </summary>
    public void Close(DateOnly closeDate)
    {
        if (Status == AccountStatus.Closed)
        {
            throw new InvalidOperationException("Account is already closed");
        }

        // Verify all positions have zero balance
        var nonZeroPositions = _positions.Where(p => p.Balance.Amount != 0).ToList();
        if (nonZeroPositions.Count > 0)
        {
            var positionCodes = string.Join(", ", nonZeroPositions.Select(p => p.PositionTypeCode));
            throw new InvalidOperationException(
                $"Cannot close account with non-zero positions: {positionCodes}");
        }

        Status = AccountStatus.Closed;
        CloseDate = closeDate;
        Touch();
    }

    /// <summary>
    /// Marks the account as dormant.
    /// </summary>
    public void MarkAsDormant()
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                $"Cannot mark account as dormant with status {Status}");
        }

        Status = AccountStatus.Dormant;
        Touch();
    }

    /// <summary>
    /// Posts a transaction to this account using the configured rules.
    /// </summary>
    public Transaction PostTransaction(
        TransactionType transactionType,
        Money amount,
        DateOnly valueDate,
        DateOnly bookingDate,
        string? reference = null,
        string? narrative = null)
    {
        ArgumentNullException.ThrowIfNull(transactionType, nameof(transactionType));

        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException(
                $"Cannot post transaction to account with status {Status}");
        }

        if (amount.Currency != Currency)
        {
            throw new InvalidOperationException(
                $"Transaction currency {amount.Currency} does not match account currency {Currency}");
        }

        var transaction = new Transaction(
            Id,
            transactionType.Code,
            amount,
            valueDate,
            bookingDate,
            reference,
            narrative);

        // Apply posting rules
        foreach (var rule in transactionType.Rules)
        {
            var position = GetPosition(rule.PositionTypeCode);
            if (position == null)
            {
                throw new InvalidOperationException(
                    $"Position type '{rule.PositionTypeCode}' not found on account");
            }

            // For now, use the transaction amount directly
            // Expression evaluation will be added later
            var entryAmount = amount;

            var entry = rule.RuleType == TransactionRuleType.Debit
                ? position.PostDebit(transaction.Id, entryAmount, valueDate)
                : position.PostCredit(transaction.Id, entryAmount, valueDate);

            transaction.AddEntry(entry);
        }

        transaction.MarkAsPosted();
        _transactions.Add(transaction);
        Touch();

        return transaction;
    }

    /// <summary>
    /// Reverses a previously posted transaction.
    /// </summary>
    public Transaction ReverseTransaction(
        Transaction originalTransaction,
        TransactionType transactionType,
        DateOnly valueDate,
        DateOnly bookingDate,
        string? reference = null,
        string? narrative = null)
    {
        ArgumentNullException.ThrowIfNull(originalTransaction, nameof(originalTransaction));

        if (originalTransaction.AccountId != Id)
        {
            throw new InvalidOperationException(
                "Cannot reverse a transaction from a different account");
        }

        if (originalTransaction.Status != TransactionStatus.Posted)
        {
            throw new InvalidOperationException(
                $"Cannot reverse transaction with status {originalTransaction.Status}");
        }

        // Create reversal with opposite entries
        var reversalTransaction = new Transaction(
            Id,
            transactionType.Code,
            originalTransaction.Amount,
            valueDate,
            bookingDate,
            reference ?? $"Reversal of {originalTransaction.Reference}",
            narrative ?? $"Reversal of transaction {originalTransaction.Id}");

        reversalTransaction.SetAsReversalOf(originalTransaction.Id);

        // Reverse each entry
        foreach (var originalEntry in originalTransaction.Entries)
        {
            var position = GetPosition(originalEntry.PositionTypeCode);
            if (position == null)
            {
                throw new InvalidOperationException(
                    $"Position type '{originalEntry.PositionTypeCode}' not found on account");
            }

            // Reverse: debits become credits and vice versa
            var entry = originalEntry.EntryType == EntryType.Debit
                ? position.PostCredit(reversalTransaction.Id, originalEntry.Amount, valueDate)
                : position.PostDebit(reversalTransaction.Id, originalEntry.Amount, valueDate);

            reversalTransaction.AddEntry(entry);
        }

        reversalTransaction.MarkAsPosted();
        originalTransaction.MarkAsReversed(reversalTransaction.Id);

        _transactions.Add(reversalTransaction);
        Touch();

        return reversalTransaction;
    }

    /// <summary>
    /// Gets a position by its type code.
    /// </summary>
    public Position? GetPosition(string positionTypeCode) =>
        _positions.FirstOrDefault(p => p.PositionTypeCode == positionTypeCode);

    /// <summary>
    /// Gets a date by its type code.
    /// </summary>
    public AccountDate? GetDate(string dateTypeCode) =>
        _dates.FirstOrDefault(d => d.DateTypeCode == dateTypeCode);

    /// <summary>
    /// Sets a date value.
    /// </summary>
    public void SetDate(string dateTypeCode, DateOnly? value)
    {
        var date = GetDate(dateTypeCode);
        if (date == null)
        {
            throw new InvalidOperationException(
                $"Date type '{dateTypeCode}' not found on account");
        }

        date.SetValue(value);
        Touch();
    }

    /// <summary>
    /// Gets a property by its type code.
    /// </summary>
    public AccountProperty? GetProperty(string propertyTypeCode) =>
        _properties.FirstOrDefault(p => p.PropertyTypeCode == propertyTypeCode);

    /// <summary>
    /// Sets a property value.
    /// </summary>
    public void SetProperty(string propertyTypeCode, string? value)
    {
        var property = GetProperty(propertyTypeCode);
        if (property == null)
        {
            throw new InvalidOperationException(
                $"Property type '{propertyTypeCode}' not found on account");
        }

        property.SetValue(value);
        Touch();
    }

    /// <summary>
    /// Schedules an event on this account.
    /// </summary>
    public ScheduledEvent ScheduleEvent(string scheduleTypeCode, DateOnly scheduledDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scheduleTypeCode, nameof(scheduleTypeCode));

        var scheduledEvent = new ScheduledEvent(Id, scheduleTypeCode, scheduledDate);
        _scheduledEvents.Add(scheduledEvent);
        Touch();

        return scheduledEvent;
    }

    /// <summary>
    /// Gets pending scheduled events for a date range.
    /// </summary>
    public IEnumerable<ScheduledEvent> GetPendingEvents(DateOnly fromDate, DateOnly toDate)
    {
        return _scheduledEvents
            .Where(e => e.Status == ScheduledEventStatus.Pending
                && e.ScheduledDate >= fromDate
                && e.ScheduledDate <= toDate)
            .OrderBy(e => e.ScheduledDate);
    }

    /// <summary>
    /// Gets the total balance across all positions.
    /// </summary>
    public Money GetTotalBalance()
    {
        var total = Money.Zero(Currency);
        foreach (var position in _positions)
        {
            total += position.Balance;
        }
        return total;
    }

    private void Touch()
    {
        LastModifiedAt = DateTimeOffset.UtcNow;
        Version++;
    }
}
