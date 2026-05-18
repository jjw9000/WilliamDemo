using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.DTOs;

public class CreateSpotRequest
{
    public int Floor { get; set; }
    public string Bay { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public SpotType SpotType { get; set; } = SpotType.Standard;
}