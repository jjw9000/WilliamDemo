using Microsoft.Extensions.Logging;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Application.Services;

public class SpotService : ISpotService
{
    private readonly ISpotRepository _spotRepository;
    private readonly ILogger<SpotService> _logger;

    public SpotService(ISpotRepository spotRepository, ILogger<SpotService> logger)
    {
        _spotRepository = spotRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<SpotResponse>> GetAllSpotsAsync(bool? available = null)
    {
        var spots = available == true
            ? await _spotRepository.GetAvailableSpotsAsync()
            : await _spotRepository.GetAllSpotsAsync();

        return spots.Select(MapToResponse);
    }

    public async Task<SpotResponse?> GetSpotByIdAsync(int id)
    {
        var spot = await _spotRepository.GetSpotByIdAsync(id);
        if (spot == null)
        {
            _logger.LogWarning("Spot with ID {SpotId} not found", id);
            return null;
        }
        return MapToResponse(spot);
    }

    public async Task<IEnumerable<string>> GetFloorsAsync()
    {
        var floors = await _spotRepository.GetDistinctFloorsAsync();
        return floors.Select(f => f.ToString());
    }

    public async Task<IEnumerable<string>> GetBaysByFloorAsync(int floor)
    {
        return await _spotRepository.GetBaysByFloorAsync(floor);
    }

    public async Task<SpotResponse> CreateSpotAsync(CreateSpotRequest request)
    {
        var spot = new ParkingSpot
        {
            Floor = request.Floor,
            Bay = request.Bay,
            SpotNumber = request.SpotNumber,
            SpotType = request.SpotType,
            Status = SpotStatus.Available
        };

        var created = await _spotRepository.CreateSpotAsync(spot);
        _logger.LogInformation("Created parking spot {SpotId} on Floor {Floor}, Bay {Bay}", created.SpotId, created.Floor, created.Bay);
        return MapToResponse(created);
    }

    public async Task<SpotResponse?> UpdateSpotStatusAsync(int id, SpotStatus status)
    {
        var spot = await _spotRepository.UpdateSpotStatusAsync(id, status);
        if (spot == null)
        {
            _logger.LogWarning("Attempted to update non-existent spot {SpotId}", id);
            return null;
        }
        _logger.LogInformation("Updated spot {SpotId} status to {Status}", id, status);
        return MapToResponse(spot);
    }

    private static SpotResponse MapToResponse(ParkingSpot spot)
    {
        return new SpotResponse
        {
            SpotId = spot.SpotId,
            Floor = spot.Floor,
            Bay = spot.Bay,
            SpotNumber = spot.SpotNumber,
            Status = spot.Status.ToString(),
            SpotType = spot.SpotType.ToString()
        };
    }
}