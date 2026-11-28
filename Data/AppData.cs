using lovemeoncemore.Models;

namespace lovemeoncemore.Data;

public static class AppData
{
    public static List<User> Users { get; } = new();
    public static List<Models.Route> Routes { get; } = new();
    public static List<Stop> Stops { get; } = new();
    public static List<RouteStop> RouteStops { get; } = new();
    public static List<Schedule> Schedules { get; } = new();
    public static List<FavoriteRoute> FavoriteRoutes { get; } = new();
    public static List<TransportAlert> TransportAlerts { get; } = new();

    static AppData()
    {
        var stop1 = new Stop { Id = 1, Name = "Площадь Победы", Address = "пл. Победы, 1", Latitude = 54.7195m, Longitude = 20.4998m };
        var stop2 = new Stop { Id = 2, Name = "Южный вокзал", Address = "ул. Железнодорожная, 15", Latitude = 54.6943m, Longitude = 20.4981m };
        var route = new Models.Route { Id = 1, Number = "3", Name = "Пл. Победы — Южный вокзал", TransportType = "Автобус" };

        Stops.AddRange(new[] { stop1, stop2 });
        Routes.Add(route);
        RouteStops.AddRange(new[]
        {
            new RouteStop { Id = 1, RouteId = 1, StopId = 1, OrderIndex = 1, Route = route, Stop = stop1 },
            new RouteStop { Id = 2, RouteId = 1, StopId = 2, OrderIndex = 2, Route = route, Stop = stop2 }
        });
        route.RouteStops = RouteStops.Where(rs => rs.RouteId == 1).ToList();

        Schedules.Add(new Schedule { Id = 1, RouteId = 1, StopId = 1, ArrivalTime = new TimeOnly(8, 30), Day = DayOfWeek.Monday, Route = route, Stop = stop1 });
        TransportAlerts.Add(new TransportAlert { Id = 1, Title = "Задержка на линии", Message = "Маршрут №3 следует с задержкой 10 минут.", Status = AlertStatus.Published });
    }
}
