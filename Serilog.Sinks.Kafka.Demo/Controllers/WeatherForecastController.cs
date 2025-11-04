using Microsoft.AspNetCore.Mvc;
using Serilog;
using Serilog.Sinks.Kafka.Demo;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        Log.Information("User {UserId} logged in at {LoginTime}", 123, DateTime.UtcNow);
        Log.Warning("Disk space low: {FreeSpace}MB remaining", 512);
        Log.Error(new InvalidOperationException("Test error"), "Something went wrong!");

        try
        {
            Console.WriteLine("شروع برنامه");
            CauseError();
            Console.WriteLine("این خط اجرا نمیشه (بعد از خطا)");
        }
        catch (Exception ex)
        {
            Console.WriteLine("خطا در Main گرفته شد:");
            Console.WriteLine(ex.GetType().Name + ": " + ex.Message);
            Console.WriteLine("---- Inner Exception ----");
            if (ex.InnerException != null)
                Console.WriteLine(ex.InnerException.GetType().Name + ": " + ex.InnerException.Message);
            Console.WriteLine("-------------------------");

            Log.Error(ex, "Exception caught in WeatherForecastController.Get");
        }
        finally
        {
            Console.WriteLine("finally در Main اجرا شد (تمیزکاری)");
        }

        var rng = new Random();
        var forecasts = new List<WeatherForecast>();
        for (int i = 0; i < 5; i++)
        {
            forecasts.Add(new WeatherForecast
            {
                TemperatureC = rng.Next(-5, 35),
                Summary = "نمونه"
            });
        }

        return forecasts;
    }

    static void CauseError()
    {
        try
        {
            Console.WriteLine("در حال انجام محاسبه...");
            int x = 10;
            int y = 0;
            int z = x / y;
            Console.WriteLine("نتیجه: " + z);
        }
        catch (DivideByZeroException dbz)
        {
            throw new InvalidOperationException("خطا در تابع CauseError: تلاش برای تقسیم بر صفر", dbz);
        }
        finally
        {
            Console.WriteLine("finally در CauseError اجرا شد");
        }
    }
}
