using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;
    private readonly ILogger<CarsController> _logger;

    public CarsController(ICarService carService, ILogger<CarsController> logger)
    {
        _carService = carService;
        _logger = logger;
    }

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInRequest request)
    {
        _logger.LogInformation("Check-in request for {LicensePlate}", request.LicensePlate);
        var car = await _carService.CheckInAsync(request);
        if (car == null) return BadRequest(new { message = "Check-in failed - car may already be checked in or no spots available" });
        return Ok(car);
    }

    [HttpPost("checkout/{licensePlate}")]
    public async Task<IActionResult> CheckOut(string licensePlate)
    {
        _logger.LogInformation("Check-out request for {LicensePlate}", licensePlate);
        var car = await _carService.CheckOutAsync(licensePlate);
        if (car == null) return NotFound(new { message = "Car not found or already checked out" });
        return Ok(car);
    }

    [HttpGet("{licensePlate}")]
    public async Task<IActionResult> GetCar(string licensePlate)
    {
        _logger.LogInformation("Getting car {LicensePlate}", licensePlate);
        var car = await _carService.GetCarByLicensePlateAsync(licensePlate);
        if (car == null) return NotFound();
        return Ok(car);
    }
}