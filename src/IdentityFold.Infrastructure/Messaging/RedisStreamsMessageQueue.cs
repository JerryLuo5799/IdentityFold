using IdentityFold.Application.Common.Interfaces;

namespace IdentityFold.Infrastructure.Messaging;

public class RedisStreamsMessageQueue : IMessageQueue
{
    public Task PublishAsync<T>(T message, CancellationToken ct = default)
    {
        // TODO: Implement Redis Streams
        throw new NotImplementedException("Redis Streams not yet implemented");
    }

    public Task SubscribeAsync<T>(string topic, Func<T, Task> handler, CancellationToken ct = default)
    {
        // TODO: Implement Redis Streams
        throw new NotImplementedException("Redis Streams not yet implemented");
    }
}
