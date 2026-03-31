namespace GurukulPro.Domain.Entities;

public class StaffAchievement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StaffId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DateAwarded { get; set; }

    public Staff Staff { get; set; } = null!;
}
