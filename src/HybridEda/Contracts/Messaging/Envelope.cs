using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Messaging;

public sealed record Envelope<T>(
string MessageId,
string CorrelationId,
string MessageType,
string SchemaVersion,
DateTimeOffset CreatedAtUtc,
string Producer,
T Payload,
string? CausationId = null,
string? TenantId = null,
string? PartitionKey = null
);
