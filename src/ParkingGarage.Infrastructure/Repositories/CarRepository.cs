using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Infrastructure.Data;

namespace ParkingGarage.Infrastructure.Repositories;

public class CarRepository : ICarRepository
{
    private readonly ParkingGarageDbContext _context;

    public CarRepository(ParkingGarageDbContext context)
    {
        _context = context;
    }

    public async Task<Car?> GetCarByLicensePlateAsync(string licensePlate)
    {
        return await _context.Cars
            .Include(c => c.AssignedSpot)
            .FirstOrDefaultAsync(c => c.LicensePlate == licensePlate);
    }

    public async Task<Car> CreateCarAsync(Car car)
    {
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();
        return car;
    }

    public async Task<Car?> UpdateCarCheckOutAsync(string licensePlate)
    {
        var car = await _context.Cars
            .Include(c => c.AssignedSpot)
            .FirstOrDefaultAsync(c => c.LicensePlate == licensePlate);

        if (car == null) return null;

        car.CheckOutTimestamp = DateTime.UtcNow;
        if (car.AssignedSpot != null)
        {
            car.AssignedSpot.Status = Application.Enums.SpotStatus.Available;
        }
        car.AssignedSpotId = null;

        await _context.SaveChangesAsync();
        return car;
    }
}