namespace GurukulPro.Application.DTOs;

public class StaffDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime? DateOfJoining { get; set; }
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public string? Gender { get; set; }
    public int? Age { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Religion { get; set; }
    public string? PersonalCategory { get; set; }
    public string? BloodGroup { get; set; }
    public string? PersonalContact { get; set; }
    public string? AlternateContact { get; set; }
    public string? PermanentAddress { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public string? JobTitle { get; set; }
    public string? Department { get; set; }
    public string? WorkScheduleTitle { get; set; }
    public string? WorkScheduleDepartment { get; set; }
    public string? WorkScheduleType { get; set; }
    public DateTime? WorkScheduleJoining { get; set; }
    public string? ReportingTitle { get; set; }
    public string? ReportingDepartment { get; set; }
    public string? ReportingType { get; set; }
    public DateTime? ReportingJoining { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateStaffDto
{
    public string FullName { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime? DateOfJoining { get; set; }
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public string? Gender { get; set; }
    public int? Age { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Religion { get; set; }
    public string? PersonalCategory { get; set; }
    public string? BloodGroup { get; set; }
    public string? PersonalContact { get; set; }
    public string? AlternateContact { get; set; }
    public string? PermanentAddress { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public string? JobTitle { get; set; }
    public string? Department { get; set; }
    public string? WorkScheduleTitle { get; set; }
    public string? WorkScheduleDepartment { get; set; }
    public string? WorkScheduleType { get; set; }
    public DateTime? WorkScheduleJoining { get; set; }
    public string? ReportingTitle { get; set; }
    public string? ReportingDepartment { get; set; }
    public string? ReportingType { get; set; }
    public DateTime? ReportingJoining { get; set; }
}

public class UpdateStaffDto : CreateStaffDto { }
