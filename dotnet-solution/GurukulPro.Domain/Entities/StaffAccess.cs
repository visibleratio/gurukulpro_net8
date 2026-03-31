namespace GurukulPro.Domain.Entities;

public class StaffAccess
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SchoolId { get; set; }
    public Guid StaffId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public string RolesJson { get; set; } = "[]";
    public string AccessSectionsJson { get; set; } = "[]";
    public string Email { get; set; } = string.Empty;
    public string StaffIdCode { get; set; } = string.Empty;
    public string? AuthUserId { get; set; }
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
}
