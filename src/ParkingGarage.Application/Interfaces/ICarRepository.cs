using ParkingGarage.Application.Entities;

namespace ParkingGarage.Application.Interfaces;

public interface ICarRepository
{
    Task<Car?> GetCarByLicensePlateAsync(string licensePlate);
    Task<Car> CreateCarAsync(Car car);
    Task<Car?> UpdateCarCheckOutAsync(string licensePlate);
}