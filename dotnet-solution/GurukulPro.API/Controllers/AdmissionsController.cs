using GurukulPro.API.Extensions;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GurukulPro.API.Controllers;

[ApiController]
[Route("api/admissions")]
//[Authorize]
public class AdmissionsController : ControllerBase
{
    private readonly IAdmissionService _admissionService;

    public AdmissionsController(IAdmissionService admissionService)
    {
        _admissionService = admissionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAdmissions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null)
    {
        var schoolId = User.GetSchoolId();
        var result = await _admissionService.GetAdmissionsAsync(schoolId, page, pageSize, status);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAdmission(Guid id)
    {
        var admission = await _admissionService.GetAdmissionByIdAsync(id);
        return admission is null ? NotFound() : Ok(admission);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAdmission([FromBody] CreateAdmissionDto dto)
    {
        var schoolId = User.GetSchoolId();
        var result = await _admissionService.CreateAdmissionAsync(schoolId, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return CreatedAtAction(nameof(GetAdmission), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAdmission(Guid id, [FromBody] UpdateAdmissionDto dto)
    {
        var result = await _admissionService.UpdateAdmissionAsync(id, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAdmission(Guid id)
    {
        var result = await _admissionService.DeleteAdmissionAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }
}
