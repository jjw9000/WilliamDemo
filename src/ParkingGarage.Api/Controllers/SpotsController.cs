using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpotsController : ControllerBase
{
    private readonly ISpotService _spotService;
    private readonly ILogger<SpotsController> _logger;

    public SpotsController(ISpotService spotService, ILogger<SpotsController> logger)
    {
        _spotService = spotService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetSpots([FromQuery] bool? available)
    {
        _logger.LogInformation("Getting spots, available filter: {Available}", available);
        var spots = await _spotService.GetAllSpotsAsync(available);
        return Ok(spots);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSpot(int id)
    {
        _logger.LogInformation("Getting spot {SpotId}", id);
        var spot = await _spotService.GetSpotByIdAsync(id);
        if (spot == null) return NotFound();
        return Ok(spot);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSpot([FromBody] CreateSpotRequest request)
    {
        _logger.LogInformation("Creating new spot on Floor {Floor}, Bay {Bay}", request.Floor, request.Bay);
        var spot = await _spotService.CreateSpotAsync(request);
        return CreatedAtAction(nameof(GetSpot), new { id = spot.SpotId }, spot);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateSpotStatus(int id, [FromBody] UpdateSpotStatusRequest request)
    {
        _logger.LogInformation("Updating spot {SpotId} status to {Status}", id, request.Status);
        var spot = await _spotService.UpdateSpotStatusAsync(id, request.Status);
        if (spot == null) return NotFound();
        return Ok(spot);
    }
}