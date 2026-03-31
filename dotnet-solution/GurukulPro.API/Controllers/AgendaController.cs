using GurukulPro.API.Extensions;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GurukulPro.API.Controllers;

[ApiController]
[Route("api/agenda")]
[Authorize]
public class AgendaController : ControllerBase
{
    private readonly IAgendaService _agendaService;

    public AgendaController(IAgendaService agendaService)
    {
        _agendaService = agendaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var schoolId = User.GetSchoolId();
        var result = await _agendaService.GetEventsAsync(schoolId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetEvent(Guid id)
    {
        var evt = await _agendaService.GetEventByIdAsync(id);
        return evt is null ? NotFound() : Ok(evt);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent([FromBody] CreateAgendaEventDto dto)
    {
        var schoolId = User.GetSchoolId();
        var createdBy = User.GetEmail();
        var result = await _agendaService.CreateEventAsync(schoolId, createdBy, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return CreatedAtAction(nameof(GetEvent), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateEvent(Guid id, [FromBody] CreateAgendaEventDto dto)
    {
        var result = await _agendaService.UpdateEventAsync(id, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEvent(Guid id)
    {
        var result = await _agendaService.DeleteEventAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }
}
