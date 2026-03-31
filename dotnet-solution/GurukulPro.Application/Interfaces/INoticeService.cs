using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface INoticeService
{
    Task<PagedResult<NoticeDto>> GetNoticesAsync(Guid schoolId, int page, int pageSize);
    Task<NoticeDto?> GetNoticeByIdAsync(Guid id);
    Task<ServiceResult<NoticeDto>> CreateNoticeAsync(Guid schoolId, string createdBy, CreateNoticeDto dto);
    Task<ServiceResult<NoticeDto>> UpdateNoticeAsync(Guid id, CreateNoticeDto dto);
    Task<ServiceResult<bool>> DeleteNoticeAsync(Guid id);
    Task<ServiceResult<bool>> PublishNoticeAsync(Guid id);
}
