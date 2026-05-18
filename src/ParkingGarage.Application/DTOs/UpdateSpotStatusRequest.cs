using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.DTOs;

public class UpdateSpotStatusRequest
{
    public SpotStatus Status { get; set; }
}