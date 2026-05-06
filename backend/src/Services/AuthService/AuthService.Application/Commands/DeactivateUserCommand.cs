using FluentValidation;
using MediatR;

namespace AuthService.Application.Commands;

public record DeactivateUserCommand(Guid UserId) : IRequest<bool>;

public class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
