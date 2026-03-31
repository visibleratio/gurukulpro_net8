using AutoMapper;
using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class StaffService : IStaffService
{
    private readonly IRepository<Staff> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<StaffService> _logger;

    public StaffService(IRepository<Staff> repo, IUnitOfWork uow, IMapper mapper, ILogger<StaffService> logger)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<StaffDto>> GetStaffAsync(Guid schoolId, int page, int pageSize, string? category = null)
    {
        var (items, total) = await _repo.GetPagedAsync(
            s => s.SchoolId == schoolId && (category == null || s.Category == category),
            page, pageSize);

        return new PagedResult<StaffDto>
        {
            Items = _mapper.Map<IEnumerable<StaffDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<StaffDto?> GetStaffByIdAsync(Guid id)
    {
        var staff = await _repo.GetByIdAsync(id);
        return staff is null ? null : _mapper.Map<StaffDto>(staff);
    }

    public async Task<ServiceResult<StaffDto>> CreateStaffAsync(Guid schoolId, CreateStaffDto dto)
    {
        try
        {
            var staff = _mapper.Map<Staff>(dto);
            staff.SchoolId = schoolId;
            await _repo.AddAsync(staff);
            await _uow.SaveChangesAsync();
            return ServiceResult<StaffDto>.Ok(_mapper.Map<StaffDto>(staff));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating staff");
            return ServiceResult<StaffDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<StaffDto>> UpdateStaffAsync(Guid id, UpdateStaffDto dto)
    {
        try
        {
            var staff = await _repo.GetByIdAsync(id);
            if (staff is null) return ServiceResult<StaffDto>.Fail("Staff not found");
            _mapper.Map(dto, staff);
            staff.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(staff);
            await _uow.SaveChangesAsync();
            return ServiceResult<StaffDto>.Ok(_mapper.Map<StaffDto>(staff));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating staff {Id}", id);
            return ServiceResult<StaffDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteStaffAsync(Guid id)
    {
        try
        {
            var staff = await _repo.GetByIdAsync(id);
            if (staff is null) return ServiceResult<bool>.Fail("Staff not found");
            await _repo.DeleteAsync(staff);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting staff {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
