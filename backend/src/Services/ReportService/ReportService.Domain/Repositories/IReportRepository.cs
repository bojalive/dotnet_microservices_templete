using ReportService.Domain.Entities;

namespace ReportService.Domain.Repositories;

public interface IReportRepository
{
    Task<Report?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(IEnumerable<Report> Items, int TotalCount)> GetAllAsync(int page, int pageSize, ReportType? type = null, CancellationToken ct = default);
    Task AddAsync(Report report, CancellationToken ct = default);
    Task UpdateAsync(Report report, CancellationToken ct = default);
}

public interface ISnapshotRepository
{
    Task<DailySnapshot?> GetAsync(DateTime date, string metricKey, CancellationToken ct = default);
    Task<IEnumerable<DailySnapshot>> GetRangeAsync(DateTime from, DateTime to, string metricKey, CancellationToken ct = default);
    Task<IEnumerable<DailySnapshot>> GetLatestByKeyPrefixAsync(string keyPrefix, CancellationToken ct = default);
    Task AddAsync(DailySnapshot snapshot, CancellationToken ct = default);
    Task UpdateAsync(DailySnapshot snapshot, CancellationToken ct = default);
}
