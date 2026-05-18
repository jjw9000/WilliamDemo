using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.DTOs;

public class SpotResponse
{
    public int SpotId { get; set; }
    public int Floor { get; set; }
    public string Bay { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string SpotType { get; set; } = string.Empty;
}