namespace GurukulPro.BlazorClient.Models;

public class StudentDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? PhotoUrl { get; set; }
    public string AdmissionNumber { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string Class { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public int RollNumber { get; set; }
    public string Status { get; set; } = "active";
    public string Fees { get; set; } = "pending";
    public string Attendance { get; set; } = "0%";
    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    public string? MotherName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StaffDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime? DateOfJoining { get; set; }
    public string? Department { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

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
}

public class NoticeDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsDraft { get; set; }
    public string DesignatedTo { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AdmissionDto
{
    public Guid Id { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string ParentName { get; set; } = string.Empty;
    public string? ParentEmail { get; set; }
    public string? ParentPhone { get; set; }
    public string ClassApplied { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
    public DateTime CreatedAt { get; set; }
}
