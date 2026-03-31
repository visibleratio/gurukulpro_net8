using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface IAgendaService
{
    Task<PagedResult<AgendaEventDto>> GetEventsAsync(Guid schoolId, int page, int pageSize);
    Task<AgendaEventDto?> GetEventByIdAsync(Guid id);
    Task<ServiceResult<AgendaEventDto>> CreateEventAsync(Guid schoolId, string createdBy, CreateAgendaEventDto dto);
    Task<ServiceResult<AgendaEventDto>> UpdateEventAsync(Guid id, CreateAgendaEventDto dto);
    Task<ServiceResult<bool>> DeleteEventAsync(Guid id);
}
