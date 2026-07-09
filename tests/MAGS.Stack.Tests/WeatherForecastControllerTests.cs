using MAGS.Stack.Api.Controllers;
using MAGS.Stack.Api.Data;
using MAGS.Stack.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MAGS.Stack.Tests;

public class WeatherForecastControllerTests
{
    [Fact]
    public async Task Get_ReturnsEmptyList_WhenDatabaseIsEmpty()
    {
        await using var context = CreateContext(nameof(Get_ReturnsEmptyList_WhenDatabaseIsEmpty));
        var controller = new WeatherForecastController(context);

        var result = await controller.Get(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecastDto>>(ok.Value);
        Assert.Empty(forecasts);
    }

    [Fact]
    public async Task Get_ReturnsForecasts_OrderedByDate()
    {
        await using var context = CreateContext(nameof(Get_ReturnsForecasts_OrderedByDate));
        context.WeatherForecasts.AddRange(
            new WeatherForecastEntry { Date = new DateOnly(2026, 7, 10), TemperatureC = 20, Summary = "Warm" },
            new WeatherForecastEntry { Date = new DateOnly(2026, 7, 8), TemperatureC = 10, Summary = "Cool" });
        await context.SaveChangesAsync();

        var controller = new WeatherForecastController(context);
        var result = await controller.Get(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecastDto>>(ok.Value).ToList();
        Assert.Equal(2, forecasts.Count);
        Assert.True(forecasts[0].Date < forecasts[1].Date);
    }

    private static AppDbContext CreateContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        return new AppDbContext(options);
    }
}
