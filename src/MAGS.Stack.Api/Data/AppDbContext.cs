using MAGS.Stack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MAGS.Stack.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<WeatherForecastEntry> WeatherForecasts => Set<WeatherForecastEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WeatherForecastEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Summary).HasMaxLength(64);
        });
    }
}
