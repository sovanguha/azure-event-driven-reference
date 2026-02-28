using Azure.Messaging.ServiceBus;
using Contracts;
using Contracts.Messaging;
using SharedKernel.Observability;

var builder = WebApplication.CreateBuilder(args);

var sbConn = builder.Configuration["SERVICEBUS_CONNECTION"];
var sbTopic = builder.Configuration["SERVICEBUS_TOPIC"] ?? "order-workflow";

builder.Services.AddSingleton(_ => new ServiceBusClient(sbConn));
builder.Services.AddSingleton(sp => sp.GetRequiredService<ServiceBusClient>().CreateSender(sbTopic));

var app = builder.Build();

app.MapPost("/orders", async (PlaceOrderCommand cmd, ServiceBusSender sender, HttpContext http, CancellationToken ct) =>
{
    var correlationId = http.Request.Headers.TryGetValue("x-correlation-id", out var c)
        ? c.ToString()
        : Correlation.NewId();

    var envelope = new Envelope<PlaceOrderCommand>(
        MessageId: Correlation.NewId(),
        CorrelationId: correlationId,
        MessageType: MessageTypes.PlaceOrder,
        SchemaVersion: "1",
        CreatedAtUtc: DateTimeOffset.UtcNow,
        Producer: "Api.Order",
        Payload: cmd,
        PartitionKey: cmd.OrderId
    );

    var body = BinaryData.FromObjectAsJson(envelope);

    var msg = new ServiceBusMessage(body)
    {
        ContentType = "application/json",
        CorrelationId = correlationId,
        MessageId = envelope.MessageId,
        Subject = envelope.MessageType
    };

    // Application properties help with routing/filtering
    msg.ApplicationProperties["schemaVersion"] = envelope.SchemaVersion;
    msg.ApplicationProperties["messageType"] = envelope.MessageType;
    msg.ApplicationProperties["partitionKey"] = envelope.PartitionKey ?? "";

    await sender.SendMessageAsync(msg, ct);

    return Results.Accepted($"/orders/{cmd.OrderId}", new { cmd.OrderId, correlationId });
});

app.Run();