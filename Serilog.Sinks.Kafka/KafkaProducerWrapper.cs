using Confluent.Kafka;

public class KafkaProducerWrapper
{
    private readonly IProducer<Null, string> _producer;

    public KafkaProducerWrapper(string bootstrapServers, bool useCompression)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            CompressionType = useCompression ? CompressionType.Snappy : CompressionType.None,
            Acks = Acks.All
        };
        _producer = new ProducerBuilder<Null, string>(config).Build();
    }

    public async Task ProduceAsync(string topic, string message)
    {
        await _producer.ProduceAsync(topic, new Message<Null, string> { Value = message });
    }

    public void Flush() => _producer.Flush(TimeSpan.FromSeconds(10));
}
