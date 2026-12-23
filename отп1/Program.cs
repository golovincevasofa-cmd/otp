
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Serilog;
using отп1.Data;

namespace отп1;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        try
        {
            Log.Information("Приложение запущено.");

            using ServiceProvider serviceProvider = IoCContainer.Build();

            var carRepository =
                serviceProvider.GetRequiredService<ICarRepository>();

            var driverRepository =
                serviceProvider.GetRequiredService<IDriverRepository>();

            var fuelRepository =
                serviceProvider.GetRequiredService<IFuelRepository>();

            var transportationRepository =
                serviceProvider.GetRequiredService<ITransportationRepository>();

            Application.Run(new Form1(
                carRepository,
                driverRepository,
                fuelRepository,
                transportationRepository));
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Ошибка при запуске приложения.");
            throw;
        }
        finally
        {
            Log.Information("Приложение завершено.");
            Log.CloseAndFlush();
        }
    }
}
