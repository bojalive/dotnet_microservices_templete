namespace Shared.Contracts.Events;

public record NotificationRequestedEvent(
    Guid NotificationId,
    Guid UserId,
    string Type,        // e.g. "email", "push", "sms"
    string Subject,
    string Body,
    DateTime RequestedAt
);
