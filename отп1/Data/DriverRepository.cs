
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using отп1.Models;

namespace отп1.Data;

public class DriverRepository : IDriverRepository
{
    private readonly DataContext _context;
    private readonly ILogger<DriverRepository> _logger;

    public DriverRepository(
        DataContext context,
        ILogger<DriverRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void Add(Driver driver)
    {
        try
        {
            _logger.LogInformation("Добавление водителя: {FullName}", driver.FullName);

            _context.Drivers.Add(driver);
            _context.SaveChanges();

            _logger.LogInformation("Водитель успешно добавлен. ID: {Id}", driver.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении водителя");
            throw;
        }
    }

    public List<Driver> GetAll()
    {
        _logger.LogInformation("Получение списка водителей");
        return _context.Drivers.ToList();
    }

    public Driver? GetById(int id)
    {
        _logger.LogInformation("Поиск водителя. ID: {Id}", id);
        return _context.Drivers.FirstOrDefault(d => d.Id == id);
    }

    public void Update(Driver driver)
    {
        try
        {
            _logger.LogInformation("Изменение водителя. ID: {Id}", driver.Id);

            _context.Drivers.Update(driver);
            _context.SaveChanges();

            _logger.LogInformation("Водитель успешно изменён. ID: {Id}", driver.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при изменении водителя. ID: {Id}", driver.Id);
            throw;
        }
    }

    public void Delete(int id)
    {
        try
        {
            _logger.LogInformation("Удаление водителя. ID: {Id}", id);

            var driver = GetById(id);

            if (driver == null)
                throw new InvalidOperationException("Водитель не найден.");

            _context.Drivers.Remove(driver);
            _context.SaveChanges();

            _logger.LogInformation("Водитель успешно удалён. ID: {Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении водителя. ID: {Id}", id);
            throw;
        }
    }
}
