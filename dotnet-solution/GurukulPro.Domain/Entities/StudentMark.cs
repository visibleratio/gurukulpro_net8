namespace GurukulPro.Domain.Entities;

public class StudentMark
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public string Class { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public decimal Marks { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal Percentage { get; set; }
    public string? Grade { get; set; }
    public string? AcademicYear { get; set; }
    public string? ExamType { get; set; }

    public Student Student { get; set; } = null!;
}
