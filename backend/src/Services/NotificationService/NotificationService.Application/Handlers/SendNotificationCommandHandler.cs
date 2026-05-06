using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Commands;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Repositories;

namespace NotificationService.Application.Handlers;

public class SendNotificationCommandHandler(
    INotificationRepository repository,
    ILogger<SendNotificationCommandHandler> logger
) : IRequestHandler<SendNotificationCommand, Guid>
{
    public async Task<Guid> Handle(SendNotificationCommand request, CancellationToken ct)
    {
        var notification = Notification.Create(request.UserId, request.Type, request.Subject, request.Body);

        try
        {
            // Plug in real email/push/SMS provider here (SendGrid, Firebase, Twilio, etc.)
            await SimulateSendAsync(notification, ct);
            notification.MarkAsSent();
            logger.LogInformation("Notification {Id} sent to user {UserId}", notification.Id, request.UserId);
        }
        catch (Exception ex)
        {
            notification.MarkAsFailed(ex.Message);
            logger.LogError(ex, "Failed to send notification to user {UserId}", request.UserId);
        }

        await repository.AddAsync(notification, ct);
        return notification.Id;
    }

    private static Task SimulateSendAsync(Notification notification, CancellationToken ct)
    {
        // Replace with actual provider: SendGrid, Firebase, Twilio, etc.
        return Task.Delay(10, ct);
    }
}
