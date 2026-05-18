using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.Interfaces;

public interface ISpotService
{
    Task<IEnumerable<SpotResponse>> GetAllSpotsAsync(bool? available = null);
    Task<SpotResponse?> GetSpotByIdAsync(int id);
    Task<IEnumerable<string>> GetFloorsAsync();
    Task<IEnumerable<string>> GetBaysByFloorAsync(int floor);
    Task<SpotResponse> CreateSpotAsync(CreateSpotRequest request);
    Task<SpotResponse?> UpdateSpotStatusAsync(int id, SpotStatus status);
}