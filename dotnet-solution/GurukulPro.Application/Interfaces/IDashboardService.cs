using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(Guid schoolId);
}
