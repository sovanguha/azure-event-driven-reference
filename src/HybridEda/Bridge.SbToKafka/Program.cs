using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Azure.Messaging.ServiceBus;
using Confluent.Kafka;
using SharedKernel.Idempotency;
using Bridge.SbToKafka;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();

var sbConn = builder.Configuration["SERVICEBUS_CONNECTION"]!;
var topic = builder.Configuration["SERVICEBUS_TOPIC"] ?? "order-workflow";
var subscription = builder.Configuration["SERVICEBUS_SUBSCRIPTION"] ?? "bridge-to-kafka";

builder.Services.AddSingleton(_ => new ServiceBusClient(sbConn));
builder.Services.AddSingleton(sp => sp.GetRequiredService<ServiceBusClient>().CreateProcessor(topic, subscription, new ServiceBusProcessorOptions
{
    AutoCompleteMessages = false,
    MaxConcurrentCalls = 4
}));

builder.Services.AddSingleton<KafkaProducer>();
builder.Services.AddHostedService<BridgeConsumer>();

await builder.Build().RunAsync();