namespace Shared.Contracts.Events;

public record UserDeactivatedEvent(Guid UserId, string Email, DateTime DeactivatedAt);
