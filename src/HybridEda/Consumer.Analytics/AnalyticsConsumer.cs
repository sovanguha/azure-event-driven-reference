using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Consumer.Analytics;

public sealed class AnalyticsConsumer : BackgroundService
{
    private readonly ILogger<AnalyticsConsumer> _logger;
    private readonly string _bootstrap;
    private readonly string _groupId;

    public AnalyticsConsumer(IConfiguration config, ILogger<AnalyticsConsumer> logger)
    {
        _logger = logger;
        _bootstrap = config["KAFKA_BOOTSTRAP"] ?? "localhost:9092";
        _groupId = config["KAFKA_GROUP"] ?? "analytics-consumer-group";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var conf = new ConsumerConfig
        {
            BootstrapServers = _bootstrap,
            GroupId = _groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };

        using var consumer = new ConsumerBuilder<string, string>(conf).Build();
        consumer.Subscribe(new[] { "orders.stream", "payments.stream" });

        _logger.LogInformation("Analytics consumer started. groupId={GroupId}", _groupId);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var cr = consumer.Consume(stoppingToken);
                _logger.LogInformation("Kafka event: topic={Topic} key={Key} offset={Offset}", cr.Topic, cr.Message.Key, cr.Offset);

                // TODO: do simple aggregation; persist to storage
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kafka consume error");
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}