
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using отп1.Models;

namespace отп1.Data;

public class TransportationRepository : ITransportationRepository
{
    private readonly DataContext _context;
    private readonly ILogger<TransportationRepository> _logger;

    public TransportationRepository(
        DataContext context,
        ILogger<TransportationRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void Add(Transportation transportation)
    {
        try
        {
            _logger.LogInformation(
                "Добавление перевозки. Автомобиль: {CarId}, Водитель: {DriverId}, Топливо: {FuelId}",
                transportation.CarId,
                transportation.DriverId,
                transportation.FuelId);

            var car = _context.Cars.Find(transportation.CarId);
            var driver = _context.Drivers.Find(transportation.DriverId);
            var fuel = _context.Fuels.Find(transportation.FuelId);

            if (car == null)
                throw new InvalidOperationException("Автомобиль не найден.");

            if (driver == null)
                throw new InvalidOperationException("Водитель не найден.");

            if (fuel == null)
                throw new InvalidOperationException("Топливо не найдено.");

            if (driver.CarId != car.Id)
                throw new InvalidOperationException(
                    "Водитель не закреплён за выбранным автомобилем.");

            _context.Transportations.Add(transportation);
            _context.SaveChanges();

            _logger.LogInformation(
                "Перевозка успешно добавлена. ID: {Id}",
                transportation.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении перевозки");
            throw;
        }
    }

    public List<Transportation> GetAll()
    {
        _logger.LogInformation("Получение списка перевозок");

        return _context.Transportations
            .Include(t => t.Car)
            .Include(t => t.Driver)
            .Include(t => t.Fuel)
            .ToList();
    }

    public Transportation? GetById(int id)
    {
        _logger.LogInformation("Поиск перевозки. ID: {Id}", id);

        return _context.Transportations
            .Include(t => t.Car)
            .Include(t => t.Driver)
            .Include(t => t.Fuel)
            .FirstOrDefault(t => t.Id == id);
    }
}
