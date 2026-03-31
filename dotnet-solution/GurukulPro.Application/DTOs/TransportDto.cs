namespace GurukulPro.Application.DTOs;

public class BusRouteDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string BusNumber { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string? Driver { get; set; }
    public string? DriverContact { get; set; }
    public string? StartPoint { get; set; }
    public string? EndPoint { get; set; }
    public string? OperatingDays { get; set; }
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<RouteStopDto> Stops { get; set; } = new();
}

public class CreateBusRouteDto
{
    public string BusNumber { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string? Driver { get; set; }
    public string? DriverContact { get; set; }
    public string? StartPoint { get; set; }
    public string? EndPoint { get; set; }
    public string? OperatingDays { get; set; }
    public string Status { get; set; } = "active";
}

public class RouteStopDto
{
    public Guid Id { get; set; }
    public Guid RouteId { get; set; }
    public string StopName { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public int StopOrder { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public class VehicleDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string? Type { get; set; }
    public string? Capacity { get; set; }
    public string? Driver { get; set; }
    public string? DriverContact { get; set; }
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
}

public class CreateVehicleDto
{
    public string VehicleNumber { get; set; } = string.Empty;
    public string? Type { get; set; }
    public string? Capacity { get; set; }
    public string? Driver { get; set; }
    public string? DriverContact { get; set; }
    public string Status { get; set; } = "active";
}
