using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedKernel.Idempotency;

public interface IIdempotencyStore
{
    Task<bool> HasProcessedAsync(string messageId, CancellationToken ct);
    Task MarkProcessedAsync(string messageId, TimeSpan ttl, CancellationToken ct);
}
