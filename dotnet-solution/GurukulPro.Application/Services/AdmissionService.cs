using AutoMapper;
using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class AdmissionService : IAdmissionService
{
    private readonly IRepository<Admission> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<AdmissionService> _logger;

    public AdmissionService(IRepository<Admission> repo, IUnitOfWork uow, IMapper mapper, ILogger<AdmissionService> logger)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<AdmissionDto>> GetAdmissionsAsync(Guid schoolId, int page, int pageSize, string? status = null)
    {
        var (items, total) = await _repo.GetPagedAsync(
            a => a.SchoolId == schoolId && (status == null || a.Status == status),
            page, pageSize);

        return new PagedResult<AdmissionDto>
        {
            Items = _mapper.Map<IEnumerable<AdmissionDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AdmissionDto?> GetAdmissionByIdAsync(Guid id)
    {
        var admission = await _repo.GetByIdAsync(id);
        return admission is null ? null : _mapper.Map<AdmissionDto>(admission);
    }

    public async Task<ServiceResult<AdmissionDto>> CreateAdmissionAsync(Guid schoolId, CreateAdmissionDto dto)
    {
        try
        {
            var admission = _mapper.Map<Admission>(dto);
            admission.SchoolId = schoolId;
            await _repo.AddAsync(admission);
            await _uow.SaveChangesAsync();
            return ServiceResult<AdmissionDto>.Ok(_mapper.Map<AdmissionDto>(admission));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating admission");
            return ServiceResult<AdmissionDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<AdmissionDto>> UpdateAdmissionAsync(Guid id, UpdateAdmissionDto dto)
    {
        try
        {
            var admission = await _repo.GetByIdAsync(id);
            if (admission is null) return ServiceResult<AdmissionDto>.Fail("Admission not found");
            _mapper.Map(dto, admission);
            admission.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(admission);
            await _uow.SaveChangesAsync();
            return ServiceResult<AdmissionDto>.Ok(_mapper.Map<AdmissionDto>(admission));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating admission {Id}", id);
            return ServiceResult<AdmissionDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteAdmissionAsync(Guid id)
    {
        try
        {
            var admission = await _repo.GetByIdAsync(id);
            if (admission is null) return ServiceResult<bool>.Fail("Admission not found");
            await _repo.DeleteAsync(admission);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting admission {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
