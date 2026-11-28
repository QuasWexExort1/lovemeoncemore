using Microsoft.AspNetCore.Mvc;
using lovemeoncemore.Data;
using lovemeoncemore.Models;

namespace lovemeoncemore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    [HttpPost("favorites")]
    public IActionResult AddFavorite(FavoriteRoute favorite)
    {
        favorite.Id = AppData.FavoriteRoutes.Count > 0 ? AppData.FavoriteRoutes.Max(f => f.Id) + 1 : 1;
        favorite.Route = AppData.Routes.FirstOrDefault(r => r.Id == favorite.RouteId);
        AppData.FavoriteRoutes.Add(favorite);
        return Ok(favorite);
    }

    [HttpGet("{userId}/favorites")]
    public IActionResult GetFavorites(int userId)
    {
        var favorites = AppData.FavoriteRoutes
            .Where(f => f.UserId == userId)
            .ToList();
        return Ok(favorites);
    }
}
