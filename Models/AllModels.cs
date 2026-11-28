namespace lovemeoncemore.Models;

public enum UserRole { Passenger, Dispatcher, Administrator }
public enum AlertStatus { Draft, Published, Expired }

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public ICollection<FavoriteRoute> FavoriteRoutes { get; set; } = new List<FavoriteRoute>();
}

public class Route
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TransportType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();
    public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}

public class Stop
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();
}

public class RouteStop
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public int StopId { get; set; }
    public int OrderIndex { get; set; }
    public Route? Route { get; set; }
    public Stop? Stop { get; set; }
}

public class Schedule
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public int StopId { get; set; }
    public TimeOnly ArrivalTime { get; set; }
    public DayOfWeek Day { get; set; }
    public Route? Route { get; set; }
    public Stop? Stop { get; set; }
}

public class FavoriteRoute
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RouteId { get; set; }
    public User? User { get; set; }
    public Route? Route { get; set; }
}

public class TransportAlert
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ValidUntil { get; set; }
    public AlertStatus Status { get; set; }
}
