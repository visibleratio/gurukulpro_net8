namespace GurukulPro.Domain.Entities;

public class Vehicle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? SchoolId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string? Type { get; set; }
    public string? Capacity { get; set; }
    public string? Driver { get; set; }
    public string? DriverContact { get; set; }
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
