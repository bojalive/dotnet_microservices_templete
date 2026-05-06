using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Commands;
using NotificationService.Domain.Entities;
using Shared.Contracts.Events;

namespace NotificationService.Application.Consumers;

/// <summary>
/// Subscribes to UserRegisteredEvent. Automatically sends a welcome email
/// when a new user registers. This is the pub/sub integration point:
/// AuthService publishes → NotificationService consumes.
/// </summary>
public class UserRegisteredConsumer(
    IMediator mediator,
    ILogger<UserRegisteredConsumer> logger
) : IConsumer<UserRegisteredEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("Sending welcome notification to {Email}", msg.Email);

        await mediator.Send(new SendNotificationCommand(
            msg.UserId,
            NotificationType.Email,
            "Welcome to Microservices Template!",
            $"Hi {msg.FirstName}, welcome aboard! Your account has been created successfully."
        ), context.CancellationToken);
    }
}
