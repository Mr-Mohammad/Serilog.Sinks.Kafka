namespace Serilog.Sinks.Kafka.Demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();


            var kafkaSection = builder.Configuration.GetSection("Serilog:Kafka");
            var kafkaOptions = kafkaSection.Get<KafkaSinkOptions>() ?? new KafkaSinkOptions();

            // configure Serilog BEFORE building host so startup logs captured
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.Kafka(kafkaOptions) // extension from your sink
                .CreateLogger();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
