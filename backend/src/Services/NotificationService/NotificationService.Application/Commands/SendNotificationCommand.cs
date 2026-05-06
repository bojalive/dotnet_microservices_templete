using FluentValidation;
using MediatR;
using NotificationService.Domain.Entities;

namespace NotificationService.Application.Commands;

public record SendNotificationCommand(
    Guid UserId,
    NotificationType Type,
    string Subject,
    string Body
) : IRequest<Guid>;

public class SendNotificationCommandValidator : AbstractValidator<SendNotificationCommand>
{
    public SendNotificationCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Body).NotEmpty().MaximumLength(4000);
    }
}
