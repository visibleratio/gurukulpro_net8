using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface IStaffService
{
    Task<PagedResult<StaffDto>> GetStaffAsync(Guid schoolId, int page, int pageSize, string? category = null);
    Task<StaffDto?> GetStaffByIdAsync(Guid id);
    Task<ServiceResult<StaffDto>> CreateStaffAsync(Guid schoolId, CreateStaffDto dto);
    Task<ServiceResult<StaffDto>> UpdateStaffAsync(Guid id, UpdateStaffDto dto);
    Task<ServiceResult<bool>> DeleteStaffAsync(Guid id);
}
