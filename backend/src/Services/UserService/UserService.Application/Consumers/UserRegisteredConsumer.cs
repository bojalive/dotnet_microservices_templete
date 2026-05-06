using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;

namespace UserService.Application.Consumers;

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
