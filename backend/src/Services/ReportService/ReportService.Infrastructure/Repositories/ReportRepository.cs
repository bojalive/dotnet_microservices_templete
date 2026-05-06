using Microsoft.EntityFrameworkCore;
using ReportService.Domain.Entities;
using ReportService.Domain.Repositories;
using ReportService.Infrastructure.Data;

namespace ReportService.Infrastructure.Repositories;

public class ReportRepository(ReportDbContext context) : IReportRepository
{
    public Task<Report?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Reports.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<(IEnumerable<Report> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, ReportType? type = null, CancellationToken ct = default)
    {
        var query = context.Reports.AsQueryable();

        if (type.HasValue)
            query = query.Where(r => r.Type == type.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Report report, CancellationToken ct = default)
    {
        await context.Reports.AddAsync(report, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Report report, CancellationToken ct = default)
    {
        context.Reports.Update(report);
        await context.SaveChangesAsync(ct);
    }
}
