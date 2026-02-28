using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedKernel.Idempotency;

public sealed class InMemoryIdempotencyStore : IIdempotencyStore
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _processed = new();

    public Task<bool> HasProcessedAsync(string messageId, CancellationToken ct)
    {
        CleanupExpired();
        return Task.FromResult(_processed.ContainsKey(messageId));
    }

    public Task MarkProcessedAsync(string messageId, TimeSpan ttl, CancellationToken ct)
    {
        CleanupExpired();
        _processed[messageId] = DateTimeOffset.UtcNow.Add(ttl);
        return Task.CompletedTask;
    }

    private void CleanupExpired()
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var kv in _processed)
        {
            if (kv.Value <= now)
                _processed.TryRemove(kv.Key, out _);
        }
    }
}
