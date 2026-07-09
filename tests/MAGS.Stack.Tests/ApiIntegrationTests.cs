using MAGS.Stack.Api.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MAGS.Stack.Tests;

public class ApiIntegrationTests : IClassFixture<MagsStackApiFactory>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(MagsStackApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Root_ReturnsRunningStatus()
    {
        var response = await _client.GetAsync("/");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("MAGS.Stack.Api", body);
    }

    [Fact]
    public async Task Alive_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/alive");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task WeatherForecast_ReturnsSeededData()
    {
        var response = await _client.GetAsync("/api/weatherforecast");
        response.EnsureSuccessStatusCode();

        var forecasts = await response.Content.ReadFromJsonAsync<List<WeatherForecastResponse>>();
        Assert.NotNull(forecasts);
        Assert.NotEmpty(forecasts);
    }

    private sealed record WeatherForecastResponse(DateOnly Date, int TemperatureC, string? Summary, int TemperatureF);
}

public class MagsStackApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:magsstack", "Host=localhost;Database=tests;Username=test;Password=test");
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("IntegrationTests"));
        });
    }
}
