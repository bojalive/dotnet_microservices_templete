using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Commands;
using NotificationService.Domain.Entities;
using Shared.Contracts.Events;

namespace NotificationService.Application.Consumers;

/// <summary>
/// Handles explicit notification requests from any other service.
/// Other services publish NotificationRequestedEvent, this consumer processes it.
/// </summary>
public class NotificationRequestedConsumer(
    IMediator mediator,
    ILogger<NotificationRequestedConsumer> logger
) : IConsumer<NotificationRequestedEvent>
{
    public async Task Consume(ConsumeContext<NotificationRequestedEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("Processing notification request {NotificationId}", msg.NotificationId);

        var type = msg.Type.ToLower() switch
        {
            "push" => NotificationType.Push,
            "sms" => NotificationType.Sms,
            _ => NotificationType.Email
        };

        await mediator.Send(new SendNotificationCommand(
            msg.UserId, type, msg.Subject, msg.Body
        ), context.CancellationToken);
    }
}
