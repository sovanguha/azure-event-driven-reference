using Confluent.Kafka;
using Microsoft.Extensions.Configuration;

namespace Bridge.SbToKafka;

public sealed class KafkaProducer : IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly string _bootstrap;

    public KafkaProducer(IConfiguration config)
    {
        _bootstrap = config["KAFKA_BOOTSTRAP"] ?? "localhost:9092";

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = _bootstrap,
            Acks = Acks.All,
            EnableIdempotence = true
        };

        _producer = new ProducerBuilder<string, string>(producerConfig).Build();
    }

    public Task ProduceAsync(string topic, string key, string value, IDictionary<string, string> headers, CancellationToken ct)
    {
        var msg = new Message<string, string>
        {
            Key = key,
            Value = value,
            Headers = new Headers()
        };

        foreach (var kv in headers)
            msg.Headers.Add(kv.Key, System.Text.Encoding.UTF8.GetBytes(kv.Value));

        return _producer.ProduceAsync(topic, msg, ct);
    }

    public void Dispose() => _producer.Dispose();
}