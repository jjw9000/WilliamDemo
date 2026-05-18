using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FloorsController : ControllerBase
{
    private readonly ISpotService _spotService;
    private readonly ILogger<FloorsController> _logger;

    public FloorsController(ISpotService spotService, ILogger<FloorsController> logger)
    {
        _spotService = spotService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetFloors()
    {
        _logger.LogInformation("Getting all floors");
        var floors = await _spotService.GetFloorsAsync();
        return Ok(floors);
    }

    [HttpGet("{floor}/bays")]
    public async Task<IActionResult> GetBaysByFloor(int floor)
    {
        _logger.LogInformation("Getting bays for floor {Floor}", floor);
        var bays = await _spotService.GetBaysByFloorAsync(floor);
        return Ok(bays);
    }
}