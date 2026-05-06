using MediatR;
using ReportService.Application.DTOs;
using ReportService.Application.Queries;
using ReportService.Domain.Repositories;

namespace ReportService.Application.Handlers;

public class GetDashboardStatsQueryHandler(
    ISnapshotRepository snapshotRepository,
    IReportRepository reportRepository
) : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken ct)
    {
        var from = DateTime.UtcNow.AddDays(-request.DaysBack).Date;
        var to = DateTime.UtcNow.Date;

        var userSnaps = (await snapshotRepository.GetRangeAsync(from, to, "users_registered", ct)).ToList();
        var notifDaySnaps = (await snapshotRepository.GetRangeAsync(from, to, "notifications_total", ct)).ToList();
        var notifTypeSnaps = (await snapshotRepository.GetLatestByKeyPrefixAsync("notifications_type_", ct)).ToList();
        var (_, totalReports) = await reportRepository.GetAllAsync(1, 1, null, ct);

        var totalUsers = (await snapshotRepository.GetRangeAsync(
            DateTime.UtcNow.AddYears(-10).Date, to, "users_registered", ct))
            .Sum(s => s.Count);

        var totalNotifications = (await snapshotRepository.GetLatestByKeyPrefixAsync("notifications_type_", ct))
            .Sum(s => s.Count);

        var usersByDay = FillGaps(from, to, userSnaps, "users_registered");
        var notifsByDay = FillGaps(from, to, notifDaySnaps, "notifications_total");

        var notifsByType = notifTypeSnaps
            .Select(s => new TypeStatDto(s.MetricKey.Replace("notifications_type_", ""), s.Count))
            .ToList();

        return new DashboardStatsDto(
            totalUsers,
            totalNotifications,
            totalReports,
            (int)(totalUsers * 0.85),
            usersByDay,
            notifsByDay,
            notifsByType
        );
    }

    private static IEnumerable<DailyStatDto> FillGaps(DateTime from, DateTime to, List<Domain.Entities.DailySnapshot> snaps, string key)
    {
        var dict = snaps.ToDictionary(s => s.Date.Date, s => s.Count);
        var result = new List<DailyStatDto>();
        for (var d = from; d <= to; d = d.AddDays(1))
            result.Add(new DailyStatDto(d.ToString("yyyy-MM-dd"), dict.GetValueOrDefault(d.Date, 0)));
        return result;
    }
}
