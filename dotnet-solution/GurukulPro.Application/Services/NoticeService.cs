using AutoMapper;
using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class NoticeService : INoticeService
{
    private readonly IRepository<Notice> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<NoticeService> _logger;

    public NoticeService(IRepository<Notice> repo, IUnitOfWork uow, IMapper mapper, ILogger<NoticeService> logger)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<NoticeDto>> GetNoticesAsync(Guid schoolId, int page, int pageSize)
    {
        var (items, total) = await _repo.GetPagedAsync(n => n.SchoolId == schoolId, page, pageSize);
        return new PagedResult<NoticeDto>
        {
            Items = _mapper.Map<IEnumerable<NoticeDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<NoticeDto?> GetNoticeByIdAsync(Guid id)
    {
        var notice = await _repo.GetByIdAsync(id);
        return notice is null ? null : _mapper.Map<NoticeDto>(notice);
    }

    public async Task<ServiceResult<NoticeDto>> CreateNoticeAsync(Guid schoolId, string createdBy, CreateNoticeDto dto)
    {
        try
        {
            var notice = _mapper.Map<Notice>(dto);
            notice.SchoolId = schoolId;
            notice.CreatedBy = createdBy;
            notice.Status = dto.IsDraft ? "draft" : "published";
            await _repo.AddAsync(notice);
            await _uow.SaveChangesAsync();
            return ServiceResult<NoticeDto>.Ok(_mapper.Map<NoticeDto>(notice));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating notice");
            return ServiceResult<NoticeDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<NoticeDto>> UpdateNoticeAsync(Guid id, CreateNoticeDto dto)
    {
        try
        {
            var notice = await _repo.GetByIdAsync(id);
            if (notice is null) return ServiceResult<NoticeDto>.Fail("Notice not found");
            _mapper.Map(dto, notice);
            notice.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(notice);
            await _uow.SaveChangesAsync();
            return ServiceResult<NoticeDto>.Ok(_mapper.Map<NoticeDto>(notice));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating notice {Id}", id);
            return ServiceResult<NoticeDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteNoticeAsync(Guid id)
    {
        try
        {
            var notice = await _repo.GetByIdAsync(id);
            if (notice is null) return ServiceResult<bool>.Fail("Notice not found");
            await _repo.DeleteAsync(notice);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting notice {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> PublishNoticeAsync(Guid id)
    {
        try
        {
            var notice = await _repo.GetByIdAsync(id);
            if (notice is null) return ServiceResult<bool>.Fail("Notice not found");
            notice.IsDraft = false;
            notice.Status = "published";
            notice.SentTime = DateTime.UtcNow;
            notice.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(notice);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing notice {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
