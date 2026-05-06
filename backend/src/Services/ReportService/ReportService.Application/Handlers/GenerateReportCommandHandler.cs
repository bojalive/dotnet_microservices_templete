using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;
using ReportService.Application.Commands;
using ReportService.Application.DTOs;
using ReportService.Domain.Entities;
using ReportService.Domain.Repositories;

namespace ReportService.Application.Handlers;

public class GenerateReportCommandHandler(
    IReportRepository reportRepository,
    ISnapshotRepository snapshotRepository,
    ILogger<GenerateReportCommandHandler> logger
) : IRequestHandler<GenerateReportCommand, ReportDto>
{
    public async Task<ReportDto> Handle(GenerateReportCommand request, CancellationToken ct)
    {
        var report = Report.Create(request.Type, request.RequestedBy);
        await reportRepository.AddAsync(report, ct);

        try
        {
            var data = request.Type switch
            {
                ReportType.UserActivity => await BuildUserActivityReportAsync(ct),
                ReportType.NotificationStats => await BuildNotificationStatsReportAsync(ct),
                ReportType.SystemOverview => await BuildSystemOverviewReportAsync(ct),
                _ => throw new ArgumentOutOfRangeException()
            };

            report.Complete(JsonSerializer.Serialize(data));
            logger.LogInformation("Report {ReportId} of type {Type} completed", report.Id, report.Type);
        }
        catch (Exception ex)
        {
            report.Fail(ex.Message);
            logger.LogError(ex, "Report {ReportId} failed", report.Id);
        }

        await reportRepository.UpdateAsync(report, ct);
        return MapToDto(report);
    }

    private async Task<object> BuildUserActivityReportAsync(CancellationToken ct)
    {
        var from = DateTime.UtcNow.AddDays(-30).Date;
        var to = DateTime.UtcNow.Date;
        var snapshots = await snapshotRepository.GetRangeAsync(from, to, "users_registered", ct);

        return new
        {
            period = new { from, to },
            totalRegistrations = snapshots.Sum(s => s.Count),
            dailyBreakdown = snapshots.Select(s => new { date = s.Date.ToString("yyyy-MM-dd"), count = s.Count })
        };
    }

    private async Task<object> BuildNotificationStatsReportAsync(CancellationToken ct)
    {
        var emailSnaps = await snapshotRepository.GetLatestByKeyPrefixAsync("notifications_", ct);
        return new
        {
            generatedAt = DateTime.UtcNow,
            byType = emailSnaps.GroupBy(s => s.MetricKey)
                               .Select(g => new { type = g.Key.Replace("notifications_", ""), total = g.Sum(s => s.Count) })
        };
    }

    private async Task<object> BuildSystemOverviewReportAsync(CancellationToken ct)
    {
        var userSnaps = await snapshotRepository.GetRangeAsync(
            DateTime.UtcNow.AddDays(-30).Date, DateTime.UtcNow.Date, "users_registered", ct);
        var notifSnaps = await snapshotRepository.GetLatestByKeyPrefixAsync("notifications_", ct);

        return new
        {
            generatedAt = DateTime.UtcNow,
            totalUsersLast30Days = userSnaps.Sum(s => s.Count),
            totalNotificationsAllTime = notifSnaps.Sum(s => s.Count)
        };
    }

    private static ReportDto MapToDto(Report r) =>
        new(r.Id, r.Type.ToString(), r.Status.ToString(), r.RequestedBy, r.Data, r.ErrorMessage, r.CompletedAt, r.CreatedAt);
}
