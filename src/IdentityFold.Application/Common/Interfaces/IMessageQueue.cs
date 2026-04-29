namespace IdentityFold.Application.Common.Interfaces;

public interface IMessageQueue
{
    Task PublishAsync<T>(T message, CancellationToken ct = default);
    Task SubscribeAsync<T>(string topic, Func<T, Task> handler, CancellationToken ct = default);
}
