using ParkingGarage.Application.DTOs;

namespace ParkingGarage.Application.Interfaces;

public interface ICarService
{
    Task<CarResponse?> CheckInAsync(CheckInRequest request);
    Task<CarResponse?> CheckOutAsync(string licensePlate);
    Task<CarResponse?> GetCarByLicensePlateAsync(string licensePlate);
}