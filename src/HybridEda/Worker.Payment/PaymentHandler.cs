using Azure.Messaging.ServiceBus;
using Contracts;
using Contracts.Messaging;
using SharedKernel.Idempotency;
using Microsoft.Extensions.Logging;

namespace Worker.Payment;

public sealed class PaymentHandler
{
    private readonly IIdempotencyStore _idempotency;
    private readonly ILogger<PaymentHandler> _logger;

    public PaymentHandler(IIdempotencyStore idempotency, ILogger<PaymentHandler> logger)
    {
        _idempotency = idempotency;
        _logger = logger;
    }

    public async Task HandleAsync(ProcessMessageEventArgs args, CancellationToken ct)
    {
        var msg = args.Message;

        // Basic contract checks
        var messageType = msg.ApplicationProperties.TryGetValue("messageType", out var t) ? t?.ToString() : msg.Subject;
        if (string.IsNullOrWhiteSpace(messageType))
        {
            await args.DeadLetterMessageAsync(msg, "MissingMessageType", "messageType/subject not provided", ct);
            return;
        }

        // Only handle PlaceOrder in this worker
        if (!string.Equals(messageType, MessageTypes.PlaceOrder, StringComparison.OrdinalIgnoreCase))
        {
            await args.CompleteMessageAsync(msg, ct);
            return;
        }

        // Idempotency
        if (await _idempotency.HasProcessedAsync(msg.MessageId, ct))
        {
            _logger.LogInformation("Duplicate message ignored. messageId={MessageId}", msg.MessageId);
            await args.CompleteMessageAsync(msg, ct);
            return;
        }

        Envelope<PlaceOrderCommand>? envelope;
        try
        {
            envelope = msg.Body.ToObjectFromJson<Envelope<PlaceOrderCommand>>();
        }
        catch
        {
            await args.DeadLetterMessageAsync(msg, "InvalidPayload", "Failed to deserialize PlaceOrder envelope", ct);
            return;
        }

        // Simulated payment call
        try
        {
            _logger.LogInformation("Processing payment for orderId={OrderId} correlationId={CorrelationId}",
                envelope.Payload.OrderId, envelope.CorrelationId);

            // TODO: call payment gateway; classify transient vs permanent
            await Task.Delay(100, ct);

            // Mark processed before completing (simple demo)
            await _idempotency.MarkProcessedAsync(msg.MessageId, TimeSpan.FromHours(24), ct);

            await args.CompleteMessageAsync(msg, ct);
        }
        catch (TimeoutException tex)
        {
            // transient -> throw to retry
            _logger.LogWarning(tex, "Transient payment failure; will retry.");
            throw;
        }
        catch (Exception ex)
        {
            // permanent -> DLQ
            _logger.LogError(ex, "Permanent payment failure; dead-lettering.");
            await args.DeadLetterMessageAsync(msg, "PaymentFailed", ex.Message, ct);
        }
    }
}