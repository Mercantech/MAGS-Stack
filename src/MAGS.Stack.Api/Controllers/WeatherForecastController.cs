using MAGS.Stack.Api.Data;
using MAGS.Stack.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MAGS.Stack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WeatherForecastDto>>> Get(CancellationToken cancellationToken)
    {
        var forecasts = await db.WeatherForecasts
            .AsNoTracking()
            .OrderBy(f => f.Date)
            .Select(f => new WeatherForecastDto(f.Date, f.TemperatureC, f.Summary))
            .ToListAsync(cancellationToken);

        return Ok(forecasts);
    }
}
