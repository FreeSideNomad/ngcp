namespace NGCP.SharedKernel.Abstractions;

/// <summary>
/// Marker interface for entities.
/// </summary>
public interface IEntity<TId> where TId : notnull
{
    TId Id { get; }
}

/// <summary>
/// Marker interface for entities with Guid identifiers.
/// </summary>
public interface IEntity : IEntity<Guid>;
