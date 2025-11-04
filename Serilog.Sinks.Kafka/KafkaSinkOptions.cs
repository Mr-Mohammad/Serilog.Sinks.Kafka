namespace Serilog.Sinks.Kafka
{
    public class KafkaSinkOptions
    {
        public string BootstrapServers { get; set; } = "localhost:9092";
        public string Topic { get; set; } = "logs";
        public int BatchSize { get; set; } = 50;
        public int RetryCount { get; set; } = 3;
        public TimeSpan FlushPeriod { get; set; } = TimeSpan.FromSeconds(5);
        public bool UseCompression { get; set; } = true;
    }

}
