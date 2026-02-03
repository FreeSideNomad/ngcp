using NGCP.SharedKernel.Events;

namespace AccountServicing.Contracts.Events;

/// <summary>
/// Published when a new account is created.
/// </summary>
public record AccountCreatedEvent : IDomainEvent
{
    public required Guid EventId { get; init; }
    public required DateTime OccurredAt { get; init; }
    public required Guid AccountId { get; init; }
    public required string AccountNumber { get; init; }
    public required string AccountTypeCode { get; init; }
    public required string CustomerId { get; init; }
    public required DateOnly OpenDate { get; init; }
}
