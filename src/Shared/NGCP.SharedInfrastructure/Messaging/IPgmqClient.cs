namespace NGCP.SharedInfrastructure.Messaging;

/// <summary>
/// PGMQ message queue client interface.
/// </summary>
public interface IPgmqClient
{
    Task CreateQueueAsync(string queueName, CancellationToken ct = default);
    Task<long> SendAsync<T>(string queueName, T message, CancellationToken ct = default) where T : class;
    Task<PgmqMessage<T>?> PopAsync<T>(string queueName, CancellationToken ct = default) where T : class;
    Task DeleteAsync(string queueName, long messageId, CancellationToken ct = default);
}

public record PgmqMessage<T>(long MessageId, T Payload, int ReadCount, DateTime EnqueuedAt);
