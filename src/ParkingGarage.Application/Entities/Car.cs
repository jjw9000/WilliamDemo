namespace ParkingGarage.Application.Entities;

public class Car
{
    public int CarId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public int? AssignedSpotId { get; set; }
    public ParkingSpot? AssignedSpot { get; set; }
    public DateTime CheckInTimestamp { get; set; }
    public DateTime? CheckOutTimestamp { get; set; }
}