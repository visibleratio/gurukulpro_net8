namespace GurukulPro.Domain.Entities;

public class School
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string SchoolName { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string SubscriptionPlan { get; set; } = "free";
    public string SubscriptionStatus { get; set; } = "active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Profile> Profiles { get; set; } = new List<Profile>();
    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
