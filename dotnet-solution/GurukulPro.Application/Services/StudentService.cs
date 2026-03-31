using AutoMapper;
using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class StudentService : IStudentService
{
    private readonly IRepository<Student> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<StudentService> _logger;

    public StudentService(IRepository<Student> repo, IUnitOfWork uow, IMapper mapper, ILogger<StudentService> logger)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<StudentDto>> GetStudentsAsync(Guid schoolId, int page, int pageSize, string? classFilter = null, string? sectionFilter = null)
    {
        var (items, total) = await _repo.GetPagedAsync(
            s => s.SchoolId == schoolId &&
                 (classFilter == null || s.Class == classFilter) &&
                 (sectionFilter == null || s.Section == sectionFilter),
            page, pageSize);

        return new PagedResult<StudentDto>
        {
            Items = _mapper.Map<IEnumerable<StudentDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<StudentDto?> GetStudentByIdAsync(Guid id)
    {
        var student = await _repo.GetByIdAsync(id);
        return student is null ? null : _mapper.Map<StudentDto>(student);
    }

    public async Task<ServiceResult<StudentDto>> CreateStudentAsync(Guid schoolId, CreateStudentDto dto)
    {
        try
        {
            var student = _mapper.Map<Student>(dto);
            student.SchoolId = schoolId;
            await _repo.AddAsync(student);
            await _uow.SaveChangesAsync();
            return ServiceResult<StudentDto>.Ok(_mapper.Map<StudentDto>(student));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating student");
            return ServiceResult<StudentDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<StudentDto>> UpdateStudentAsync(Guid id, UpdateStudentDto dto)
    {
        try
        {
            var student = await _repo.GetByIdAsync(id);
            if (student is null) return ServiceResult<StudentDto>.Fail("Student not found");
            _mapper.Map(dto, student);
            student.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(student);
            await _uow.SaveChangesAsync();
            return ServiceResult<StudentDto>.Ok(_mapper.Map<StudentDto>(student));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating student {Id}", id);
            return ServiceResult<StudentDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteStudentAsync(Guid id)
    {
        try
        {
            var student = await _repo.GetByIdAsync(id);
            if (student is null) return ServiceResult<bool>.Fail("Student not found");
            await _repo.DeleteAsync(student);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting student {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> TransferStudentAsync(Guid id, string field, string value)
    {
        try
        {
            var student = await _repo.GetByIdAsync(id);
            if (student is null) return ServiceResult<bool>.Fail("Student not found");
            if (field == "class") student.Class = value;
            else if (field == "section") student.Section = value;
            else return ServiceResult<bool>.Fail("Invalid field");
            student.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(student);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transferring student {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
