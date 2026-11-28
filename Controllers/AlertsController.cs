using Microsoft.AspNetCore.Mvc;
using lovemeoncemore.Data;
using lovemeoncemore.Models;

namespace lovemeoncemore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetPublished()
    {
        var alerts = AppData.TransportAlerts
            .Where(a => a.Status == AlertStatus.Published)
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
        return Ok(alerts);
    }

    [HttpPost]
    public IActionResult Create(TransportAlert alert)
    {
        alert.Id = AppData.TransportAlerts.Count > 0 ? AppData.TransportAlerts.Max(a => a.Id) + 1 : 1;
        alert.CreatedAt = DateTime.UtcNow;
        alert.Status = AlertStatus.Published;
        AppData.TransportAlerts.Add(alert);
        return Ok(alert);
    }
}
