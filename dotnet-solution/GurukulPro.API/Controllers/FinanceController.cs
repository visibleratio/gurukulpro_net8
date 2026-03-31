using GurukulPro.API.Extensions;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GurukulPro.API.Controllers;

[ApiController]
[Route("api/finance")]
[Authorize]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _financeService;

    public FinanceController(IFinanceService financeService)
    {
        _financeService = financeService;
    }

    [HttpGet("fee-types")]
    public async Task<IActionResult> GetFeeTypes()
    {
        var schoolId = User.GetSchoolId();
        var result = await _financeService.GetFeeTypesAsync(schoolId);
        return Ok(result);
    }

    [HttpPost("fee-types")]
    public async Task<IActionResult> CreateFeeType([FromBody] CreateFeeTypeDto dto)
    {
        var schoolId = User.GetSchoolId();
        var result = await _financeService.CreateFeeTypeAsync(schoolId, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPut("fee-types/{id:guid}")]
    public async Task<IActionResult> UpdateFeeType(Guid id, [FromBody] CreateFeeTypeDto dto)
    {
        var result = await _financeService.UpdateFeeTypeAsync(id, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpDelete("fee-types/{id:guid}")]
    public async Task<IActionResult> DeleteFeeType(Guid id)
    {
        var result = await _financeService.DeleteFeeTypeAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }

    [HttpGet("fee-records")]
    public async Task<IActionResult> GetFeeRecords(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? studentId = null)
    {
        var schoolId = User.GetSchoolId();
        var result = await _financeService.GetFeeRecordsAsync(schoolId, page, pageSize, studentId);
        return Ok(result);
    }

    [HttpPost("fee-records")]
    public async Task<IActionResult> CreateFeeRecord([FromBody] CreateFeeRecordDto dto)
    {
        var schoolId = User.GetSchoolId();
        var result = await _financeService.CreateFeeRecordAsync(schoolId, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpGet("expenses")]
    public async Task<IActionResult> GetExpenses([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var schoolId = User.GetSchoolId();
        var result = await _financeService.GetExpensesAsync(schoolId, page, pageSize);
        return Ok(result);
    }

    [HttpPost("expenses")]
    public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseDto dto)
    {
        var schoolId = User.GetSchoolId();
        var result = await _financeService.CreateExpenseAsync(schoolId, dto);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpDelete("expenses/{id:guid}")]
    public async Task<IActionResult> DeleteExpense(Guid id)
    {
        var result = await _financeService.DeleteExpenseAsync(id);
        if (!result.Success) return BadRequest(new { error = result.Error });
        return NoContent();
    }
}
