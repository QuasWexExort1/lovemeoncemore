using Microsoft.AspNetCore.Mvc;
using lovemeoncemore.Data;
using lovemeoncemore.Models;

namespace lovemeoncemore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StopsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(AppData.Stops);
    }

    [HttpGet("{id}/schedule")]
    public IActionResult GetSchedule(int id)
    {
        var schedules = AppData.Schedules
            .Where(s => s.StopId == id)
            .OrderBy(s => s.ArrivalTime)
            .ToList();
        return Ok(schedules);
    }

    [HttpPost]
    public IActionResult Create(Stop stop)
    {
        stop.Id = AppData.Stops.Count > 0 ? AppData.Stops.Max(s => s.Id) + 1 : 1;
        AppData.Stops.Add(stop);
        return Ok(stop);
    }
}
