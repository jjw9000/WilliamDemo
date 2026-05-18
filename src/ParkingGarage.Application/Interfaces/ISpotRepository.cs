using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.Interfaces;

public interface ISpotRepository
{
    Task<IEnumerable<ParkingSpot>> GetAllSpotsAsync();
    Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync();
    Task<ParkingSpot?> GetSpotByIdAsync(int id);
    Task<IEnumerable<ParkingSpot>> GetSpotsByFloorAsync(int floor);
    Task<IEnumerable<string>> GetBaysByFloorAsync(int floor);
    Task<IEnumerable<int>> GetDistinctFloorsAsync();
    Task<ParkingSpot> CreateSpotAsync(ParkingSpot spot);
    Task<ParkingSpot?> UpdateSpotStatusAsync(int id, SpotStatus status);
}