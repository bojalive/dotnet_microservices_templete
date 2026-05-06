using FluentValidation;
using MediatR;

namespace AuthService.Application.Commands;

public record PromoteToAdminCommand(Guid UserId) : IRequest<bool>;

public class PromoteToAdminCommandValidator : AbstractValidator<PromoteToAdminCommand>
{
    public PromoteToAdminCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
