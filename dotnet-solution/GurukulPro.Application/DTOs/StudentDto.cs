namespace GurukulPro.Application.DTOs;

public class StudentDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? PhotoUrl { get; set; }
    public string AdmissionNumber { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
    public string? AadhaarNumber { get; set; }
    public string? Category { get; set; }
    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    public string? FatherEmail { get; set; }
    public string? FatherOccupation { get; set; }
    public string? FatherWorkplace { get; set; }
    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    public string? MotherEmail { get; set; }
    public string? MotherOccupation { get; set; }
    public string? MotherWorkplace { get; set; }
    public string? CurrentAddress { get; set; }
    public string? CurrentCity { get; set; }
    public string? CurrentDistrict { get; set; }
    public string? CurrentState { get; set; }
    public string? CurrentPincode { get; set; }
    public string? PermanentAddress { get; set; }
    public string? PermanentCity { get; set; }
    public string? PermanentDistrict { get; set; }
    public string? PermanentState { get; set; }
    public string? PermanentPincode { get; set; }
    public string Class { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public int RollNumber { get; set; }
    public string? AdmissionDate { get; set; }
    public string? PreviousSchool { get; set; }
    public string? LastClassPassed { get; set; }
    public string? PreviousCgpa { get; set; }
    public string Status { get; set; } = "active";
    public string Fees { get; set; } = "pending";
    public string Attendance { get; set; } = "0%";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateStudentDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public string AdmissionNumber { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
    public string? AadhaarNumber { get; set; }
    public string? Category { get; set; }
    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    public string? FatherEmail { get; set; }
    public string? FatherOccupation { get; set; }
    public string? FatherWorkplace { get; set; }
    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    public string? MotherEmail { get; set; }
    public string? MotherOccupation { get; set; }
    public string? MotherWorkplace { get; set; }
    public string? CurrentAddress { get; set; }
    public string? CurrentCity { get; set; }
    public string? CurrentDistrict { get; set; }
    public string? CurrentState { get; set; }
    public string? CurrentPincode { get; set; }
    public string? PermanentAddress { get; set; }
    public string? PermanentCity { get; set; }
    public string? PermanentDistrict { get; set; }
    public string? PermanentState { get; set; }
    public string? PermanentPincode { get; set; }
    public string Class { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public int RollNumber { get; set; }
    public string? AdmissionDate { get; set; }
    public string? PreviousSchool { get; set; }
    public string? LastClassPassed { get; set; }
    public string? PreviousCgpa { get; set; }
}

public class UpdateStudentDto : CreateStudentDto
{
    public string? Status { get; set; }
    public string? Fees { get; set; }
    public string? Attendance { get; set; }
}
