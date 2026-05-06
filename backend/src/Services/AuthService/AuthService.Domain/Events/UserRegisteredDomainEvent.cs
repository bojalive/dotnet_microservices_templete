using Shared.Domain;

namespace AuthService.Domain.Events;

public record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName
) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
