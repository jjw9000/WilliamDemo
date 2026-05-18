using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.Entities;

public class ParkingSpot
{
    public int SpotId { get; set; }
    public int Floor { get; set; }
    public string Bay { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public SpotStatus Status { get; set; } = SpotStatus.Available;
    public SpotType SpotType { get; set; } = SpotType.Standard;
}