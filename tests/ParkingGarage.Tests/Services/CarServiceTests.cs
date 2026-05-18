using Microsoft.Extensions.Logging;
using Moq;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Application.Services;

namespace ParkingGarage.Tests.Services;

public class CarServiceTests
{
    private readonly Mock<ICarRepository> _mockCarRepo;
    private readonly Mock<ISpotRepository> _mockSpotRepo;
    private readonly Mock<ILogger<CarService>> _mockLogger;
    private readonly CarService _service;

    public CarServiceTests()
    {
        _mockCarRepo = new Mock<ICarRepository>();
        _mockSpotRepo = new Mock<ISpotRepository>();
        _mockLogger = new Mock<ILogger<CarService>>();
        _service = new CarService(_mockCarRepo.Object, _mockSpotRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task CheckInAsync_WithAvailableSpot_ChecksInCar()
    {
        var request = new CheckInRequest { LicensePlate = "ABC-123" };
        var availableSpot = new ParkingSpot { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available };
        var createdCar = new Car { CarId = 1, LicensePlate = "ABC-123", AssignedSpotId = 1, CheckInTimestamp = DateTime.UtcNow };

        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("ABC-123")).ReturnsAsync((Car?)null);
        _mockSpotRepo.Setup(r => r.GetAvailableSpotsAsync()).ReturnsAsync(new List<ParkingSpot> { availableSpot });
        _mockSpotRepo.Setup(r => r.UpdateSpotStatusAsync(1, SpotStatus.Occupied)).ReturnsAsync(availableSpot);
        _mockCarRepo.Setup(r => r.CreateCarAsync(It.IsAny<Car>())).ReturnsAsync(createdCar);

        var result = await _service.CheckInAsync(request);

        Assert.NotNull(result);
        Assert.Equal("ABC-123", result.LicensePlate);
    }

    [Fact]
    public async Task CheckInAsync_NoAvailableSpots_ReturnsNull()
    {
        var request = new CheckInRequest { LicensePlate = "ABC-123" };

        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("ABC-123")).ReturnsAsync((Car?)null);
        _mockSpotRepo.Setup(r => r.GetAvailableSpotsAsync()).ReturnsAsync(new List<ParkingSpot>());

        var result = await _service.CheckInAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task CheckOutAsync_ExistingCar_CheckOutsAndFreesSpot()
    {
        var spot = new ParkingSpot { SpotId = 1, Status = SpotStatus.Occupied };
        var car = new Car { CarId = 1, LicensePlate = "ABC-123", AssignedSpotId = 1, AssignedSpot = spot, CheckInTimestamp = DateTime.UtcNow, CheckOutTimestamp = DateTime.UtcNow };

        _mockCarRepo.Setup(r => r.UpdateCarCheckOutAsync("ABC-123")).ReturnsAsync(car);

        var result = await _service.CheckOutAsync("ABC-123");

        Assert.NotNull(result);
        Assert.NotNull(result.CheckOutTimestamp);
    }

    [Fact]
    public async Task GetCarByLicensePlateAsync_ExistingCar_ReturnsCar()
    {
        var car = new Car { CarId = 1, LicensePlate = "ABC-123", CheckInTimestamp = DateTime.UtcNow };
        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("ABC-123")).ReturnsAsync(car);

        var result = await _service.GetCarByLicensePlateAsync("ABC-123");

        Assert.NotNull(result);
        Assert.Equal("ABC-123", result.LicensePlate);
    }

    [Fact]
    public async Task GetCarByLicensePlateAsync_NonExistent_ReturnsNull()
    {
        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("XYZ-999")).ReturnsAsync((Car?)null);

        var result = await _service.GetCarByLicensePlateAsync("XYZ-999");

        Assert.Null(result);
    }
}