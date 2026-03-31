namespace GurukulPro.Application.DTOs;

public class DashboardStatsDto
{
    public int TotalStudents { get; set; }
    public int TotalStaff { get; set; }
    public int TotalTeachers { get; set; }
    public int PendingAdmissions { get; set; }
    public decimal TotalFeeCollected { get; set; }
    public decimal TotalFeesPending { get; set; }
    public decimal TotalExpenses { get; set; }
    public int ActiveBusRoutes { get; set; }
    public int TotalVehicles { get; set; }
    public int UnreadNotifications { get; set; }
    public List<RecentActivityDto> RecentActivities { get; set; } = new();
}

public class RecentActivityDto
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
