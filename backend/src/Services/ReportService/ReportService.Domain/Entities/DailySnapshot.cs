using Shared.Domain;

namespace ReportService.Domain.Entities;

public class DailySnapshot : BaseEntity
{
    public DateTime Date { get; private set; }
    public string MetricKey { get; private set; } = string.Empty;
    public int Count { get; private set; }

    private DailySnapshot() { }

    public static DailySnapshot Create(DateTime date, string metricKey) =>
        new() { Date = date.Date, MetricKey = metricKey, Count = 0 };

    public void Increment() => Count++;
    public void Add(int amount) => Count += amount;
}
