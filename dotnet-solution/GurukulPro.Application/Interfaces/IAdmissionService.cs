using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface IAdmissionService
{
    Task<PagedResult<AdmissionDto>> GetAdmissionsAsync(Guid schoolId, int page, int pageSize, string? status = null);
    Task<AdmissionDto?> GetAdmissionByIdAsync(Guid id);
    Task<ServiceResult<AdmissionDto>> CreateAdmissionAsync(Guid schoolId, CreateAdmissionDto dto);
    Task<ServiceResult<AdmissionDto>> UpdateAdmissionAsync(Guid id, UpdateAdmissionDto dto);
    Task<ServiceResult<bool>> DeleteAdmissionAsync(Guid id);
}
