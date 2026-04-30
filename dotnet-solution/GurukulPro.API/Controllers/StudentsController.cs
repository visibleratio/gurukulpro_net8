using GurukulPro.API.Extensions;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GurukulPro.API.Controllers;

[ApiController]
[Route("api/students")]
//[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? classFilter = null,
        [FromQuery] string? sectionFilter = null)
    {
        var schoolId = User.GetSchoolId();
        var result = await _studentService.GetStudentsAsync(schoolId, page, pageSize, classFilter, sectionFilter);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetStudent(Guid id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto dto)
    {
        var schoolId = User.GetSchoolId();
        var result = await _studentService.CreateStudentAsync(schoolId, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return CreatedAtAction(nameof(GetStudent), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStudent(Guid id, [FromBody] UpdateStudentDto dto)
    {
        var result = await _studentService.UpdateStudentAsync(id, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteStudent(Guid id)
    {
        var result = await _studentService.DeleteStudentAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }

    [HttpPatch("{id:guid}/transfer")]
    public async Task<IActionResult> TransferStudent(Guid id, [FromBody] TransferStudentRequest request)
    {
        var result = await _studentService.TransferStudentAsync(id, request.Field, request.Value);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok();
    }
}

public record TransferStudentRequest(string Field, string Value);
