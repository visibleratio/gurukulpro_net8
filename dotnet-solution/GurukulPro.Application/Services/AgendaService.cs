using AutoMapper;
using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class AgendaService : IAgendaService
{
    private readonly IRepository<AgendaEvent> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<AgendaService> _logger;

    public AgendaService(IRepository<AgendaEvent> repo, IUnitOfWork uow, IMapper mapper, ILogger<AgendaService> logger)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<AgendaEventDto>> GetEventsAsync(Guid schoolId, int page, int pageSize)
    {
        var (items, total) = await _repo.GetPagedAsync(e => e.SchoolId == schoolId, page, pageSize);
        return new PagedResult<AgendaEventDto>
        {
            Items = _mapper.Map<IEnumerable<AgendaEventDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AgendaEventDto?> GetEventByIdAsync(Guid id)
    {
        var evt = await _repo.GetByIdAsync(id);
        return evt is null ? null : _mapper.Map<AgendaEventDto>(evt);
    }

    public async Task<ServiceResult<AgendaEventDto>> CreateEventAsync(Guid schoolId, string createdBy, CreateAgendaEventDto dto)
    {
        try
        {
            var evt = _mapper.Map<AgendaEvent>(dto);
            evt.SchoolId = schoolId;
            evt.CreatedBy = createdBy;
            await _repo.AddAsync(evt);
            await _uow.SaveChangesAsync();
            return ServiceResult<AgendaEventDto>.Ok(_mapper.Map<AgendaEventDto>(evt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating agenda event");
            return ServiceResult<AgendaEventDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<AgendaEventDto>> UpdateEventAsync(Guid id, CreateAgendaEventDto dto)
    {
        try
        {
            var evt = await _repo.GetByIdAsync(id);
            if (evt is null) return ServiceResult<AgendaEventDto>.Fail("Event not found");
            _mapper.Map(dto, evt);
            evt.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(evt);
            await _uow.SaveChangesAsync();
            return ServiceResult<AgendaEventDto>.Ok(_mapper.Map<AgendaEventDto>(evt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating agenda event {Id}", id);
            return ServiceResult<AgendaEventDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteEventAsync(Guid id)
    {
        try
        {
            var evt = await _repo.GetByIdAsync(id);
            if (evt is null) return ServiceResult<bool>.Fail("Event not found");
            await _repo.DeleteAsync(evt);
            await _uow.SaveChangesAsync();
            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting agenda event {Id}", id);
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}
