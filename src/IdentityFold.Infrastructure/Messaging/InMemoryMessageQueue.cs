using IdentityFold.Application.Common.Interfaces;
using System.Collections.Concurrent;

namespace IdentityFold.Infrastructure.Messaging;

public class InMemoryMessageQueue : IMessageQueue
{
    private readonly ConcurrentDictionary<string, ConcurrentBag<Func<object, Task>>> _handlers = new();

    public Task PublishAsync<T>(T message, CancellationToken ct = default)
    {
        var topic = typeof(T).Name;
        if (_handlers.TryGetValue(topic, out var handlers))
        {
            var tasks = handlers.Select(h => h(message!));
            return Task.WhenAll(tasks);
        }
        return Task.CompletedTask;
    }

    public Task SubscribeAsync<T>(string topic, Func<T, Task> handler, CancellationToken ct = default)
    {
        var handlers = _handlers.GetOrAdd(topic, _ => new ConcurrentBag<Func<object, Task>>());
        handlers.Add(obj => handler((T)obj));
        return Task.CompletedTask;
    }
}
