using Microsoft.Extensions.Logging;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Application.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;
    private readonly ISpotRepository _spotRepository;
    private readonly ILogger<CarService> _logger;

    public CarService(ICarRepository carRepository, ISpotRepository spotRepository, ILogger<CarService> logger)
    {
        _carRepository = carRepository;
        _spotRepository = spotRepository;
        _logger = logger;
    }

    public async Task<CarResponse?> CheckInAsync(CheckInRequest request)
    {
        var existingCar = await _carRepository.GetCarByLicensePlateAsync(request.LicensePlate);
        if (existingCar != null && existingCar.CheckOutTimestamp == null)
        {
            _logger.LogWarning("Car with license plate {LicensePlate} is already checked in", request.LicensePlate);
            return null;
        }

        var availableSpot = (await _spotRepository.GetAvailableSpotsAsync()).FirstOrDefault();
        if (availableSpot == null)
        {
            _logger.LogWarning("No available parking spots for check-in of {LicensePlate}", request.LicensePlate);
            return null;
        }

        var car = new Car
        {
            LicensePlate = request.LicensePlate,
            AssignedSpotId = availableSpot.SpotId,
            CheckInTimestamp = DateTime.UtcNow
        };

        availableSpot.Status = SpotStatus.Occupied;
        await _spotRepository.UpdateSpotStatusAsync(availableSpot.SpotId, SpotStatus.Occupied);

        var created = await _carRepository.CreateCarAsync(car);
        _logger.LogInformation("Car {LicensePlate} checked in at spot {SpotId}", request.LicensePlate, availableSpot.SpotId);

        return MapToResponse(created);
    }

    public async Task<CarResponse?> CheckOutAsync(string licensePlate)
    {
        var car = await _carRepository.UpdateCarCheckOutAsync(licensePlate);
        if (car == null)
        {
            _logger.LogWarning("Car with license plate {LicensePlate} not found for check-out", licensePlate);
            return null;
        }
        _logger.LogInformation("Car {LicensePlate} checked out", licensePlate);
        return MapToResponse(car);
    }

    public async Task<CarResponse?> GetCarByLicensePlateAsync(string licensePlate)
    {
        var car = await _carRepository.GetCarByLicensePlateAsync(licensePlate);
        if (car == null)
        {
            _logger.LogWarning("Car with license plate {LicensePlate} not found", licensePlate);
            return null;
        }
        return MapToResponse(car);
    }

    private static CarResponse MapToResponse(Car car)
    {
        return new CarResponse
        {
            CarId = car.CarId,
            LicensePlate = car.LicensePlate,
            AssignedSpotId = car.AssignedSpotId,
            CheckInTimestamp = car.CheckInTimestamp,
            CheckOutTimestamp = car.CheckOutTimestamp
        };
    }
}