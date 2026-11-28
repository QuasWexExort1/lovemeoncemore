using Microsoft.AspNetCore.Mvc;
using lovemeoncemore.Data;

namespace lovemeoncemore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoutesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(AppData.Routes);
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string from, [FromQuery] string to)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            return BadRequest("Укажите начальную и конечную остановки.");

        var routes = AppData.Routes
            .Where(r => r.RouteStops.Any(s => s.Stop != null && s.Stop.Name.Contains(from, StringComparison.OrdinalIgnoreCase)) &&
                        r.RouteStops.Any(s => s.Stop != null && s.Stop.Name.Contains(to, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (!routes.Any())
            return NotFound("Подходящий маршрут не найден.");

        return Ok(routes);
    }

    [HttpPost]
    public IActionResult Create(Models.Route route)
    {
        route.Id = AppData.Routes.Count > 0 ? AppData.Routes.Max(r => r.Id) + 1 : 1;
        AppData.Routes.Add(route);
        return Ok(route);
    }
}
