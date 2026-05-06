using AuthService.Application.Commands;
using AuthService.Domain.Exceptions;
using AuthService.Domain.Repositories;
using MassTransit;
using MediatR;
using Shared.Contracts.Events;

namespace AuthService.Application.Handlers;

public class DeactivateUserCommandHandler(
    IUserRepository userRepository,
    IPublishEndpoint publishEndpoint
) : IRequestHandler<DeactivateUserCommand, bool>
{
    public async Task<bool> Handle(DeactivateUserCommand request, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, ct)
            ?? throw new UserNotFoundException(request.UserId);

        user.Deactivate();
        await userRepository.UpdateAsync(user, ct);

        await publishEndpoint.Publish(
            new UserDeactivatedEvent(user.Id, user.Email, DateTime.UtcNow), ct);

        return true;
    }
}
