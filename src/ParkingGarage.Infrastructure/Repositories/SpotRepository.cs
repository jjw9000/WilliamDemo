using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Infrastructure.Data;

namespace ParkingGarage.Infrastructure.Repositories;

public class SpotRepository : ISpotRepository
{
    private readonly ParkingGarageDbContext _context;

    public SpotRepository(ParkingGarageDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ParkingSpot>> GetAllSpotsAsync()
    {
        return await _context.ParkingSpots.ToListAsync();
    }

    public async Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync()
    {
        return await _context.ParkingSpots
            .Where(s => s.Status == SpotStatus.Available)
            .ToListAsync();
    }

    public async Task<ParkingSpot?> GetSpotByIdAsync(int id)
    {
        return await _context.ParkingSpots.FindAsync(id);
    }

    public async Task<IEnumerable<ParkingSpot>> GetSpotsByFloorAsync(int floor)
    {
        return await _context.ParkingSpots
            .Where(s => s.Floor == floor)
            .ToListAsync();
    }

    public async Task<IEnumerable<string>> GetBaysByFloorAsync(int floor)
    {
        return await _context.ParkingSpots
            .Where(s => s.Floor == floor)
            .Select(s => s.Bay)
            .Distinct()
            .ToListAsync();
    }

    public async Task<IEnumerable<int>> GetDistinctFloorsAsync()
    {
        return await _context.ParkingSpots
            .Select(s => s.Floor)
            .Distinct()
            .OrderBy(f => f)
            .ToListAsync();
    }

    public async Task<ParkingSpot> CreateSpotAsync(ParkingSpot spot)
    {
        _context.ParkingSpots.Add(spot);
        await _context.SaveChangesAsync();
        return spot;
    }

    public async Task<ParkingSpot?> UpdateSpotStatusAsync(int id, SpotStatus status)
    {
        var spot = await _context.ParkingSpots.FindAsync(id);
        if (spot == null) return null;
        spot.Status = status;
        await _context.SaveChangesAsync();
        return spot;
    }
}