namespace GurukulPro.Application.DTOs;

public class AdmissionDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string ParentName { get; set; } = string.Empty;
    public string? ParentEmail { get; set; }
    public string? ParentPhone { get; set; }
    public string ClassApplied { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public string Status { get; set; } = "pending";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateAdmissionDto
{
    public string StudentName { get; set; } = string.Empty;
    public string ParentName { get; set; } = string.Empty;
    public string? ParentEmail { get; set; }
    public string? ParentPhone { get; set; }
    public string ClassApplied { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
}

public class UpdateAdmissionDto : CreateAdmissionDto
{
    public string Status { get; set; } = "pending";
}
