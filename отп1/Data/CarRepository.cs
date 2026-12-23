
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using отп1.Models;

namespace отп1.Data;

public class CarRepository : ICarRepository
{
    private readonly DataContext _context;
    private readonly ILogger<CarRepository> _logger;

    public CarRepository(
        DataContext context,
        ILogger<CarRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void Add(Car car)
    {
        try
        {
            _logger.LogInformation("Добавление автомобиля: {Brand} {Model}", car.Brand, car.Model);

            _context.Cars.Add(car);
            _context.SaveChanges();

            _logger.LogInformation("Автомобиль успешно добавлен. ID: {Id}", car.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении автомобиля");
            throw;
        }
    }

    public List<Car> GetAll()
    {
        _logger.LogInformation("Получение списка автомобилей");
        return _context.Cars.ToList();
    }

    public Car? GetById(int id)
    {
        _logger.LogInformation("Поиск автомобиля. ID: {Id}", id);
        return _context.Cars.FirstOrDefault(c => c.Id == id);
    }

    public void Update(Car car)
    {
        try
        {
            _logger.LogInformation("Изменение автомобиля. ID: {Id}", car.Id);

            _context.Cars.Update(car);
            _context.SaveChanges();

            _logger.LogInformation("Автомобиль успешно изменён. ID: {Id}", car.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при изменении автомобиля. ID: {Id}", car.Id);
            throw;
        }
    }

    public void Delete(int id)
    {
        try
        {
            _logger.LogInformation("Удаление автомобиля. ID: {Id}", id);

            var car = GetById(id);

            if (car == null)
                throw new InvalidOperationException("Автомобиль не найден.");

            _context.Cars.Remove(car);
            _context.SaveChanges();

            _logger.LogInformation("Автомобиль успешно удалён. ID: {Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении автомобиля. ID: {Id}", id);
            throw;
        }
    }
}
