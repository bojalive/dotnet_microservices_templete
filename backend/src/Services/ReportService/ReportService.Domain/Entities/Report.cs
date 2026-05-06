using Shared.Domain;

namespace ReportService.Domain.Entities;

public enum ReportType { UserActivity, NotificationStats, SystemOverview }
public enum ReportStatus { Pending, Completed, Failed }

public class Report : AggregateRoot
{
    public ReportType Type { get; private set; }
    public ReportStatus Status { get; private set; } = ReportStatus.Pending;
    public string RequestedBy { get; private set; } = string.Empty;
    public string? Data { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private Report() { }

    public static Report Create(ReportType type, string requestedBy)
    {
        var report = new Report { Type = type, RequestedBy = requestedBy };
        report.IncrementVersion();
        return report;
    }

    public void Complete(string jsonData)
    {
        Data = jsonData;
        Status = ReportStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        IncrementVersion();
        SetUpdatedAt();
    }

    public void Fail(string errorMessage)
    {
        ErrorMessage = errorMessage;
        Status = ReportStatus.Failed;
        CompletedAt = DateTime.UtcNow;
        IncrementVersion();
        SetUpdatedAt();
    }
}
