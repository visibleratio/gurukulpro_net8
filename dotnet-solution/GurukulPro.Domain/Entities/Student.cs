using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GurukulPro.Domain.Entities;

[Table("students", Schema = "gurukulpro")]
public class Student
{
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("school_id")]
    public Guid? SchoolId { get; set; }

    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    [Column("photo_url")]
    public string? PhotoUrl { get; set; }

    [Column("admission_number")]
    public string AdmissionNumber { get; set; } = string.Empty;

    [Column("gender")]
    public string? Gender { get; set; }

    [Column("date_of_birth")]
    public DateTime? DateOfBirth { get; set; }

    [Column("nationality")]
    public string? Nationality { get; set; }

    [Column("aadhaar_number")]
    public string? AadhaarNumber { get; set; }

    [Column("category")]
    public string? Category { get; set; }

    [Column("father_name")]
    public string? FatherName { get; set; }

    [Column("father_phone")]
    public string? FatherPhone { get; set; }

    [Column("father_email")]
    public string? FatherEmail { get; set; }

    [Column("father_occupation")]
    public string? FatherOccupation { get; set; }

    [Column("father_workplace")]
    public string? FatherWorkplace { get; set; }

    [Column("mother_name")]
    public string? MotherName { get; set; }

    [Column("mother_phone")]
    public string? MotherPhone { get; set; }

    [Column("mother_email")]
    public string? MotherEmail { get; set; }

    [Column("mother_occupation")]
    public string? MotherOccupation { get; set; }

    [Column("mother_workplace")]
    public string? MotherWorkplace { get; set; }

    [Column("current_address")]
    public string? CurrentAddress { get; set; }

    [Column("current_city")]
    public string? CurrentCity { get; set; }

    [Column("current_district")]
    public string? CurrentDistrict { get; set; }

    [Column("current_state")]
    public string? CurrentState { get; set; }

    [Column("current_pincode")]
    public string? CurrentPincode { get; set; }

    [Column("permanent_address")]
    public string? PermanentAddress { get; set; }

    [Column("permanent_city")]
    public string? PermanentCity { get; set; }

    [Column("permanent_district")]
    public string? PermanentDistrict { get; set; }

    [Column("permanent_state")]
    public string? PermanentState { get; set; }

    [Column("permanent_pincode")]
    public string? PermanentPincode { get; set; }

    [Column("class")]
    public string Class { get; set; } = string.Empty;

    [Column("section")]
    public string Section { get; set; } = string.Empty;

    [Column("roll_number")]
    public int RollNumber { get; set; }

    [Column("admission_date")]
    public DateTime? AdmissionDate { get; set; }

    [Column("previous_school")]
    public string? PreviousSchool { get; set; }

    [Column("last_class_passed")]
    public string? LastClassPassed { get; set; }

    [Column("previous_cgpa")]
    public string? PreviousCgpa { get; set; }

    [Column("status")]
    public string Status { get; set; } = "active";

    [Column("fees")]
    public string Fees { get; set; } = "pending";

    [Column("attendance")]
    public string Attendance { get; set; } = "0%";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Column("admission_id")]
    public Guid? AdmissionId { get; set; }

    public School? School { get; set; }

    public ICollection<StudentDocument> Documents { get; set; } = new List<StudentDocument>();
    public ICollection<FeeRecord> FeeRecords { get; set; } = new List<FeeRecord>();
    public ICollection<StudentMark> Marks { get; set; } = new List<StudentMark>();
}