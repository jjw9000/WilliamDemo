namespace ParkingGarage.Application.DTOs;

public class CarResponse
{
    public int CarId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public int? AssignedSpotId { get; set; }
    public DateTime CheckInTimestamp { get; set; }
    public DateTime? CheckOutTimestamp { get; set; }
}