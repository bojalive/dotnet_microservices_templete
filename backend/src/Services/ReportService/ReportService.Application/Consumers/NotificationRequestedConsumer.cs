using MassTransit;
using Microsoft.Extensions.Logging;
using ReportService.Domain.Entities;
using ReportService.Domain.Repositories;
using Shared.Contracts.Events;

namespace ReportService.Application.Consumers;

public class NotificationRequestedConsumer(
    ISnapshotRepository snapshotRepository,
    ILogger<NotificationRequestedConsumer> logger
) : IConsumer<NotificationRequestedEvent>
{
    public async Task Consume(ConsumeContext<NotificationRequestedEvent> context)
    {
        var today = DateTime.UtcNow.Date;
        var typeKey = $"notifications_type_{context.Message.Type.ToLowerInvariant()}";
        var totalKey = "notifications_total";

        await UpsertSnapshotAsync(today, typeKey, context.CancellationToken);
        await UpsertSnapshotAsync(today, totalKey, context.CancellationToken);

        logger.LogInformation(
            "Notification snapshot updated for type {Type} on {Date}",
            context.Message.Type, today.ToString("yyyy-MM-dd"));
    }

    private async Task UpsertSnapshotAsync(DateTime date, string metricKey, CancellationToken ct)
    {
        var snapshot = await snapshotRepository.GetAsync(date, metricKey, ct);

        if (snapshot is null)
        {
            snapshot = DailySnapshot.Create(date, metricKey);
            snapshot.Increment();
            await snapshotRepository.AddAsync(snapshot, ct);
        }
        else
        {
            snapshot.Increment();
            await snapshotRepository.UpdateAsync(snapshot, ct);
        }
    }
}
