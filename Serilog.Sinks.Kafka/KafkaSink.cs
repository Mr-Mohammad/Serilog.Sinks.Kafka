using Serilog.Core;
using Serilog.Events;
using Serilog.Sinks.Kafka;
using System.Collections.Concurrent;
using System.Text.Json;

public class KafkaSink : ILogEventSink, IDisposable
{
    private readonly KafkaSinkOptions _options;
    private readonly KafkaProducerWrapper _producer;
    private readonly BlockingCollection<LogEvent> _queue;
    private readonly CancellationTokenSource _cts;
    private readonly Task _worker;

    public KafkaSink(KafkaSinkOptions options)
    {
        _options = options;
        _producer = new KafkaProducerWrapper(options.BootstrapServers, options.UseCompression);
        _queue = new BlockingCollection<LogEvent>();
        _cts = new CancellationTokenSource();

        _worker = Task.Run(ProcessQueueAsync);
    }

    public void Emit(LogEvent logEvent)
    {
        _queue.Add(logEvent);
    }

    private async Task ProcessQueueAsync()
    {
        var batch = new List<LogEvent>();
        while (!_cts.Token.IsCancellationRequested)
        {
            while (_queue.TryTake(out var logEvent))
            {
                batch.Add(logEvent);
                if (batch.Count >= _options.BatchSize)
                    break;
            }

            if (batch.Count > 0)
            {
                foreach (var logEvent in batch)
                {
                    var json = JsonSerializer.Serialize(new
                    {
                        Timestamp = logEvent.Timestamp,
                        Level = logEvent.Level.ToString(),
                        Message = logEvent.RenderMessage(),
                        Exception = logEvent.Exception?.ToString()
                    });
                    await _producer.ProduceAsync(_options.Topic, json);
                }
                batch.Clear();
            }

            await Task.Delay(_options.FlushPeriod);
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _worker.Wait();
        _producer.Flush();
    }
}
