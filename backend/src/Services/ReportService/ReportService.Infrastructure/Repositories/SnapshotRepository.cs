using Microsoft.EntityFrameworkCore;
using ReportService.Domain.Entities;
using ReportService.Domain.Repositories;
using ReportService.Infrastructure.Data;

namespace ReportService.Infrastructure.Repositories;

public class SnapshotRepository(ReportDbContext context) : ISnapshotRepository
{
    public Task<DailySnapshot?> GetAsync(DateTime date, string metricKey, CancellationToken ct = default) =>
        context.DailySnapshots
            .FirstOrDefaultAsync(s => s.Date == date.Date && s.MetricKey == metricKey, ct);

    public async Task<IEnumerable<DailySnapshot>> GetRangeAsync(
        DateTime from, DateTime to, string metricKey, CancellationToken ct = default) =>
        await context.DailySnapshots
            .Where(s => s.MetricKey == metricKey && s.Date >= from.Date && s.Date <= to.Date)
            .OrderBy(s => s.Date)
            .ToListAsync(ct);

    public async Task<IEnumerable<DailySnapshot>> GetLatestByKeyPrefixAsync(
        string keyPrefix, CancellationToken ct = default) =>
        await context.DailySnapshots
            .Where(s => s.MetricKey.StartsWith(keyPrefix))
            .GroupBy(s => s.MetricKey)
            .Select(g => g.OrderByDescending(s => s.Date).First())
            .ToListAsync(ct);

    public async Task AddAsync(DailySnapshot snapshot, CancellationToken ct = default)
    {
        await context.DailySnapshots.AddAsync(snapshot, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(DailySnapshot snapshot, CancellationToken ct = default)
    {
        context.DailySnapshots.Update(snapshot);
        await context.SaveChangesAsync(ct);
    }
}
