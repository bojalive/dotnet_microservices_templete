using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReportService.Domain.Repositories;
using ReportService.Infrastructure.Data;
using ReportService.Infrastructure.Repositories;

namespace ReportService.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ReportDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("ReportDb"),
                npgsql => npgsql.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null)));

        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<ISnapshotRepository, SnapshotRepository>();

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ReportDbContext>();
        await context.Database.MigrateAsync();
    }
}
