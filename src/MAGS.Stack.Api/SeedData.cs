using MAGS.Stack.Api.Data;
using MAGS.Stack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MAGS.Stack.Api;

public static class SeedData
{
  private static readonly string[] Summaries =
  [
      "Freezing", "Bracing", "Chilly", "Cool", "Mild",
      "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
  ];

  public static void EnsureSeedData(AppDbContext db)
  {
    if (db.WeatherForecasts.Any())
    {
      return;
    }

    var forecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecastEntry
    {
      Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
      TemperatureC = Random.Shared.Next(-20, 55),
      Summary = Summaries[Random.Shared.Next(Summaries.Length)]
    });

    db.WeatherForecasts.AddRange(forecasts);
    db.SaveChanges();
  }
}
