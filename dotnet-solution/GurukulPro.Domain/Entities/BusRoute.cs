namespace GurukulPro.Domain.Entities;

public class BusRoute
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? SchoolId { get; set; }
    public string BusNumber { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string? Driver { get; set; }
    public string? DriverContact { get; set; }
    public string? StartPoint { get; set; }
    public string? EndPoint { get; set; }
    public string? OperatingDays { get; set; }
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RouteStop> Stops { get; set; } = new List<RouteStop>();
}
