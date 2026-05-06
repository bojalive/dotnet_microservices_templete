using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;

namespace UserService.Application.Consumers;

/// <summary>
/// Subscribes to UserRegisteredEvent published by AuthService.
/// Creates a matching user profile in the UserService database.
/// This is the pub/sub integration point between AuthService → UserService.
/// </summary>
public class UserRegisteredConsumer(
    IUserProfileRepository repository,
    ILogger<UserRegisteredConsumer> logger
) : IConsumer<UserRegisteredEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("Received UserRegisteredEvent for {UserId}", msg.UserId);

        if (await repository.ExistsAsync(msg.UserId, context.CancellationToken))
        {
            logger.LogWarning("UserProfile {UserId} already exists, skipping", msg.UserId);
            return;
        }

        var profile = UserProfile.Create(msg.UserId, msg.Email, msg.FirstName, msg.LastName);
        await repository.AddAsync(profile, context.CancellationToken);

        logger.LogInformation("Created UserProfile for {UserId}", msg.UserId);
    }
}
