namespace GurukulPro.Domain.Entities;

public class RouteStop
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RouteId { get; set; }
    public string StopName { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public int StopOrder { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public BusRoute Route { get; set; } = null!;
}
