namespace Shared.Contracts.Events;

public record NotificationRequestedEvent(
    Guid NotificationId,
    Guid UserId,
    string Type,
    string Subject,
    string Body,
    DateTime RequestedAt
);
