using Microsoft.Extensions.Logging;
using Moq;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Application.Services;

namespace ParkingGarage.Tests.Services;

public class SpotServiceTests
{
    private readonly Mock<ISpotRepository> _mockSpotRepo;
    private readonly Mock<ILogger<SpotService>> _mockLogger;
    private readonly SpotService _service;

    public SpotServiceTests()
    {
        _mockSpotRepo = new Mock<ISpotRepository>();
        _mockLogger = new Mock<ILogger<SpotService>>();
        _service = new SpotService(_mockSpotRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllSpotsAsync_ReturnsAllSpots()
    {
        var spots = new List<ParkingSpot>
        {
            new() { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available },
            new() { SpotId = 2, Floor = 1, Bay = "A", SpotNumber = "2", Status = SpotStatus.Occupied }
        };
        _mockSpotRepo.Setup(r => r.GetAllSpotsAsync()).ReturnsAsync(spots);

        var result = await _service.GetAllSpotsAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllSpotsAsync_WithAvailableFilter_ReturnsOnlyAvailable()
    {
        var spots = new List<ParkingSpot>
        {
            new() { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available }
        };
        _mockSpotRepo.Setup(r => r.GetAvailableSpotsAsync()).ReturnsAsync(spots);

        var result = await _service.GetAllSpotsAsync(available: true);

        Assert.Single(result);
        Assert.Equal("Available", result.First().Status);
    }

    [Fact]
    public async Task CreateSpotAsync_CreatesAndReturnsSpot()
    {
        var request = new CreateSpotRequest { Floor = 1, Bay = "A", SpotNumber = "1" };
        var createdSpot = new ParkingSpot { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available };
        _mockSpotRepo.Setup(r => r.CreateSpotAsync(It.IsAny<ParkingSpot>())).ReturnsAsync(createdSpot);

        var result = await _service.CreateSpotAsync(request);

        Assert.Equal(1, result.SpotId);
        Assert.Equal("Available", result.Status);
    }

    [Fact]
    public async Task UpdateSpotStatusAsync_UpdatesExistingSpot()
    {
        var spot = new ParkingSpot { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Occupied };
        _mockSpotRepo.Setup(r => r.UpdateSpotStatusAsync(1, SpotStatus.Occupied)).ReturnsAsync(spot);

        var result = await _service.UpdateSpotStatusAsync(1, SpotStatus.Occupied);

        Assert.NotNull(result);
        Assert.Equal("Occupied", result.Status);
    }

    [Fact]
    public async Task UpdateSpotStatusAsync_NonExistent_ReturnsNull()
    {
        _mockSpotRepo.Setup(r => r.UpdateSpotStatusAsync(999, It.IsAny<SpotStatus>())).ReturnsAsync((ParkingSpot?)null);

        var result = await _service.UpdateSpotStatusAsync(999, SpotStatus.Occupied);

        Assert.Null(result);
    }
}