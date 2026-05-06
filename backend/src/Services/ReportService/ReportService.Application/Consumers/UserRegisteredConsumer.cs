using MassTransit;
using Microsoft.Extensions.Logging;
using ReportService.Domain.Entities;
using ReportService.Domain.Repositories;
using Shared.Contracts.Events;

namespace ReportService.Application.Consumers;

public class UserRegisteredConsumer(
    ISnapshotRepository snapshotRepository,
    ILogger<UserRegisteredConsumer> logger
) : IConsumer<UserRegisteredEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        var today = DateTime.UtcNow.Date;
        var metricKey = "users_registered";

        var snapshot = await snapshotRepository.GetAsync(today, metricKey, context.CancellationToken);

        if (snapshot is null)
        {
            snapshot = DailySnapshot.Create(today, metricKey);
            snapshot.Increment();
            await snapshotRepository.AddAsync(snapshot, context.CancellationToken);
        }
        else
        {
            snapshot.Increment();
            await snapshotRepository.UpdateAsync(snapshot, context.CancellationToken);
        }

        logger.LogInformation(
            "Snapshot updated: {MetricKey} for {Date}, new count: {Count}",
            metricKey, today.ToString("yyyy-MM-dd"), snapshot.Count);
    }
}
