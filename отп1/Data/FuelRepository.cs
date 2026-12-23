
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using отп1.Models;

namespace отп1.Data;

public class FuelRepository : IFuelRepository
{
    private readonly DataContext _context;
    private readonly ILogger<FuelRepository> _logger;

    public FuelRepository(
        DataContext context,
        ILogger<FuelRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void Add(Fuel fuel)
    {
        try
        {
            _logger.LogInformation("Добавление топлива: {Name}", fuel.Name);

            _context.Fuels.Add(fuel);
            _context.SaveChanges();

            _logger.LogInformation("Топливо успешно добавлено. ID: {Id}", fuel.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении топлива");
            throw;
        }
    }

    public List<Fuel> GetAll()
    {
        _logger.LogInformation("Получение списка топлива");
        return _context.Fuels.ToList();
    }

    public Fuel? GetById(int id)
    {
        _logger.LogInformation("Поиск топлива. ID: {Id}", id);
        return _context.Fuels.FirstOrDefault(f => f.Id == id);
    }

    public void Update(Fuel fuel)
    {
        try
        {
            _logger.LogInformation("Изменение топлива. ID: {Id}", fuel.Id);

            _context.Fuels.Update(fuel);
            _context.SaveChanges();

            _logger.LogInformation("Топливо успешно изменено. ID: {Id}", fuel.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при изменении топлива. ID: {Id}", fuel.Id);
            throw;
        }
    }

    public void Delete(int id)
    {
        try
        {
            _logger.LogInformation("Удаление топлива. ID: {Id}", id);

            var fuel = GetById(id);

            if (fuel == null)
                throw new InvalidOperationException("Топливо не найдено.");

            _context.Fuels.Remove(fuel);
            _context.SaveChanges();

            _logger.LogInformation("Топливо успешно удалено. ID: {Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении топлива. ID: {Id}", id);
            throw;
        }
    }
}
