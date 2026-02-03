namespace NGCP.SharedKernel.Abstractions;

/// <summary>
/// Marker interface for aggregate roots.
/// </summary>
public interface IAggregateRoot
{
    Guid Id { get; }
}
