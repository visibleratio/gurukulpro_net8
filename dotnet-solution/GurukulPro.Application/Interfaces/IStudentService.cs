using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetStudentsAsync(Guid schoolId, int page, int pageSize, string? classFilter = null, string? sectionFilter = null);
    Task<StudentDto?> GetStudentByIdAsync(Guid id);
    Task<ServiceResult<StudentDto>> CreateStudentAsync(Guid schoolId, CreateStudentDto dto);
    Task<ServiceResult<StudentDto>> UpdateStudentAsync(Guid id, UpdateStudentDto dto);
    Task<ServiceResult<bool>> DeleteStudentAsync(Guid id);
    Task<ServiceResult<bool>> TransferStudentAsync(Guid id, string field, string value);
}
