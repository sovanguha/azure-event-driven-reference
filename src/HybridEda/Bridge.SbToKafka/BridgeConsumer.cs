using Azure.Messaging.ServiceBus;
using Contracts.Messaging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedKernel.Idempotency;

namespace Bridge.SbToKafka;

public sealed class BridgeConsumer : BackgroundService
{
    private readonly ServiceBusProcessor _processor;
    private readonly KafkaProducer _kafka;
    private readonly IIdempotencyStore _idempotency;
    private readonly ILogger<BridgeConsumer> _logger;

    public BridgeConsumer(ServiceBusProcessor processor, KafkaProducer kafka, IIdempotencyStore idempotency, ILogger<BridgeConsumer> logger)
    {
        _processor = processor;
        _kafka = kafka;
        _idempotency = idempotency;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor.ProcessMessageAsync += OnMessage;
        _processor.ProcessErrorAsync += OnError;

        _logger.LogInformation("Bridge starting...");
        await _processor.StartProcessingAsync(stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task OnMessage(ProcessMessageEventArgs args)
    {
        var msg = args.Message;

        // Bridge typically forwards EVENTS (not commands) - but demo keeps it generic
        var messageType = msg.ApplicationProperties.TryGetValue("messageType", out var t) ? t?.ToString() : msg.Subject;
        if (string.IsNullOrWhiteSpace(messageType))
        {
            await args.DeadLetterMessageAsync(msg, "MissingMessageType", "messageType/subject not provided", args.CancellationToken);
            return;
        }

        // Idempotency: don’t forward same message twice
        if (await _idempotency.HasProcessedAsync(msg.MessageId, args.CancellationToken))
        {
            _logger.LogInformation("Duplicate ignored (bridge). messageId={MessageId}", msg.MessageId);
            await args.CompleteMessageAsync(msg, args.CancellationToken);
            return;
        }

        // Choose Kafka topic by messageType (simple routing)
        var kafkaTopic = messageType switch
        {
            MessageTypes.PaymentCaptured or MessageTypes.PaymentFailed => "payments.stream",
            MessageTypes.PlaceOrder => "orders.stream",
            _ => "orders.stream"
        };

        var key = msg.ApplicationProperties.TryGetValue("partitionKey", out var pk) ? pk?.ToString() ?? msg.MessageId : msg.MessageId;

        // Forward raw JSON body (envelope)
        var payloadJson = msg.Body.ToString();

        var headers = new Dictionary<string, string>
        {
            ["messageId"] = msg.MessageId,
            ["correlationId"] = msg.CorrelationId ?? "",
            ["messageType"] = messageType,
            ["schemaVersion"] = msg.ApplicationProperties.TryGetValue("schemaVersion", out var sv) ? sv?.ToString() ?? "1" : "1",
            ["producer"] = "Bridge.SbToKafka"
        };

        await _kafka.ProduceAsync(kafkaTopic, key, payloadJson, headers, args.CancellationToken);

        await _idempotency.MarkProcessedAsync(msg.MessageId, TimeSpan.FromHours(24), args.CancellationToken);
        await args.CompleteMessageAsync(msg, args.CancellationToken);
    }

    private Task OnError(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Bridge Service Bus error. Source={Source}", args.ErrorSource);
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _processor.StopProcessingAsync(cancellationToken);
        await _processor.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}