using GurukulPro.API.Extensions;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GurukulPro.API.Controllers;

[ApiController]
[Route("api/transport")]
[Authorize]
public class TransportController : ControllerBase
{
    private readonly ITransportService _transportService;

    public TransportController(ITransportService transportService)
    {
        _transportService = transportService;
    }

    [HttpGet("routes")]
    public async Task<IActionResult> GetRoutes()
    {
        var schoolId = User.GetSchoolId();
        var result = await _transportService.GetRoutesAsync(schoolId);
        return Ok(result);
    }

    [HttpGet("routes/{id:guid}")]
    public async Task<IActionResult> GetRoute(Guid id)
    {
        var route = await _transportService.GetRouteByIdAsync(id);
        return route is null ? NotFound() : Ok(route);
    }

    [HttpPost("routes")]
    public async Task<IActionResult> CreateRoute([FromBody] CreateBusRouteDto dto)
    {
        var schoolId = User.GetSchoolId();
        var result = await _transportService.CreateRouteAsync(schoolId, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPut("routes/{id:guid}")]
    public async Task<IActionResult> UpdateRoute(Guid id, [FromBody] CreateBusRouteDto dto)
    {
        var result = await _transportService.UpdateRouteAsync(id, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpDelete("routes/{id:guid}")]
    public async Task<IActionResult> DeleteRoute(Guid id)
    {
        var result = await _transportService.DeleteRouteAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }

    [HttpGet("vehicles")]
    public async Task<IActionResult> GetVehicles()
    {
        var schoolId = User.GetSchoolId();
        var result = await _transportService.GetVehiclesAsync(schoolId);
        return Ok(result);
    }

    [HttpPost("vehicles")]
    public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleDto dto)
    {
        var schoolId = User.GetSchoolId();
        var result = await _transportService.CreateVehicleAsync(schoolId, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPut("vehicles/{id:guid}")]
    public async Task<IActionResult> UpdateVehicle(Guid id, [FromBody] CreateVehicleDto dto)
    {
        var result = await _transportService.UpdateVehicleAsync(id, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpDelete("vehicles/{id:guid}")]
    public async Task<IActionResult> DeleteVehicle(Guid id)
    {
        var result = await _transportService.DeleteVehicleAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }
}
