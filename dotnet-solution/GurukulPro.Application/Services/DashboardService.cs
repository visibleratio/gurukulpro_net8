using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GurukulPro.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IRepository<Student> _studentRepo;
    private readonly IRepository<Staff> _staffRepo;
    private readonly IRepository<Admission> _admissionRepo;
    private readonly IRepository<FeeRecord> _feeRecordRepo;
    private readonly IRepository<Expense> _expenseRepo;
    private readonly IRepository<BusRoute> _routeRepo;
    private readonly IRepository<Vehicle> _vehicleRepo;
    private readonly IRepository<Notification> _notificationRepo;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(
        IRepository<Student> studentRepo,
        IRepository<Staff> staffRepo,
        IRepository<Admission> admissionRepo,
        IRepository<FeeRecord> feeRecordRepo,
        IRepository<Expense> expenseRepo,
        IRepository<BusRoute> routeRepo,
        IRepository<Vehicle> vehicleRepo,
        IRepository<Notification> notificationRepo,
        ILogger<DashboardService> logger)
    {
        _studentRepo = studentRepo;
        _staffRepo = staffRepo;
        _admissionRepo = admissionRepo;
        _feeRecordRepo = feeRecordRepo;
        _expenseRepo = expenseRepo;
        _routeRepo = routeRepo;
        _vehicleRepo = vehicleRepo;
        _notificationRepo = notificationRepo;
        _logger = logger;
    }

    public async Task<DashboardStatsDto> GetStatsAsync(Guid schoolId)
    {
        var students = await _studentRepo.FindAsync(s => s.SchoolId == schoolId);
        var staff = await _staffRepo.FindAsync(s => s.SchoolId == schoolId);
        var admissions = await _admissionRepo.FindAsync(a => a.SchoolId == schoolId && a.Status == "pending");
        var feeRecords = await _feeRecordRepo.FindAsync(f => f.SchoolId == schoolId);
        var expenses = await _expenseRepo.FindAsync(e => e.SchoolId == schoolId);
        var routes = await _routeRepo.FindAsync(r => r.SchoolId == schoolId && r.Status == "active");
        var vehicles = await _vehicleRepo.FindAsync(v => v.SchoolId == schoolId);
        var notifications = await _notificationRepo.FindAsync(n => n.SchoolId == schoolId && !n.IsRead);

        var feeList = feeRecords.ToList();
        var expenseList = expenses.ToList();

        return new DashboardStatsDto
        {
            TotalStudents = students.Count(),
            TotalStaff = staff.Count(),
            TotalTeachers = staff.Count(s => s.Category == "teaching"),
            PendingAdmissions = admissions.Count(),
            TotalFeeCollected = feeList.Sum(f => f.AmountPaid),
            TotalFeesPending = feeList.Sum(f => f.AmountDue - f.AmountPaid),
            TotalExpenses = expenseList.Sum(e => e.Amount),
            ActiveBusRoutes = routes.Count(),
            TotalVehicles = vehicles.Count(),
            UnreadNotifications = notifications.Count()
        };
    }
}
