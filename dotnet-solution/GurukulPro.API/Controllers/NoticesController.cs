using GurukulPro.API.Extensions;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GurukulPro.API.Controllers;

[ApiController]
[Route("api/notices")]
[Authorize]
public class NoticesController : ControllerBase
{
    private readonly INoticeService _noticeService;

    public NoticesController(INoticeService noticeService)
    {
        _noticeService = noticeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotices([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var schoolId = User.GetSchoolId();
        var result = await _noticeService.GetNoticesAsync(schoolId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetNotice(Guid id)
    {
        var notice = await _noticeService.GetNoticeByIdAsync(id);
        return notice is null ? NotFound() : Ok(notice);
    }

    [HttpPost]
    public async Task<IActionResult> CreateNotice([FromBody] CreateNoticeDto dto)
    {
        var schoolId = User.GetSchoolId();
        var createdBy = User.GetEmail();
        var result = await _noticeService.CreateNoticeAsync(schoolId, createdBy, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return CreatedAtAction(nameof(GetNotice), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateNotice(Guid id, [FromBody] CreateNoticeDto dto)
    {
        var result = await _noticeService.UpdateNoticeAsync(id, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> PublishNotice(Guid id)
    {
        var result = await _noticeService.PublishNoticeAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteNotice(Guid id)
    {
        var result = await _noticeService.DeleteNoticeAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }
}
