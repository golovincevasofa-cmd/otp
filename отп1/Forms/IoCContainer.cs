
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace отп1.Data;

public static class IoCContainer
{
    public static ServiceProvider Build()
    {
        var services = new ServiceCollection();

        services.AddLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddSerilog(Log.Logger);
        });

        services.AddDbContext<DataContext>();

        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();
        services.AddScoped<IFuelRepository, FuelRepository>();
        services.AddScoped<ITransportationRepository, TransportationRepository>();

        return services.BuildServiceProvider();
    }
}
