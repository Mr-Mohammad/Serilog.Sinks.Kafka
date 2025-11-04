using Serilog.Configuration;
namespace Serilog.Sinks.Kafka
{
    public static class KafkaSinkExtensions
    {
        public static LoggerConfiguration Kafka(
            this LoggerSinkConfiguration loggerConfiguration,
            KafkaSinkOptions options)
        {
            return loggerConfiguration.Sink(new KafkaSink(options));
        }
    }

}
