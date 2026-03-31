using GurukulPro.Application.Interfaces;
using GurukulPro.Application.Mappings;
using GurukulPro.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GurukulPro.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<GurukulProMappingProfile>());

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<INoticeService, NoticeService>();
        services.AddScoped<IFinanceService, FinanceService>();
        services.AddScoped<ITransportService, TransportService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAdmissionService, AdmissionService>();
        services.AddScoped<IAgendaService, AgendaService>();

        return services;
    }
}
