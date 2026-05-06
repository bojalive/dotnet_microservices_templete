using Shared.Domain;

namespace NotificationService.Domain.Entities;

public enum NotificationStatus { Pending, Sent, Failed }
public enum NotificationType { Email, Push, Sms }

public class Notification : AggregateRoot
{
    public Guid UserId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public NotificationStatus Status { get; private set; } = NotificationStatus.Pending;
    public string? ErrorMessage { get; private set; }
    public DateTime? SentAt { get; private set; }

    private Notification() { }

    public static Notification Create(Guid userId, NotificationType type, string subject, string body)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            Subject = subject,
            Body = body
        };
        notification.IncrementVersion();
        return notification;
    }

    public void MarkAsSent()
    {
        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
        IncrementVersion();
        SetUpdatedAt();
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = NotificationStatus.Failed;
        ErrorMessage = errorMessage;
        IncrementVersion();
        SetUpdatedAt();
    }
}
