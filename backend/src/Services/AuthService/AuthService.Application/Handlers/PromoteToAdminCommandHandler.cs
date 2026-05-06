using AuthService.Application.Commands;
using AuthService.Domain.Exceptions;
using AuthService.Domain.Repositories;
using MediatR;

namespace AuthService.Application.Handlers;

public class PromoteToAdminCommandHandler(IUserRepository userRepository)
    : IRequestHandler<PromoteToAdminCommand, bool>
{
    public async Task<bool> Handle(PromoteToAdminCommand request, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, ct)
            ?? throw new UserNotFoundException(request.UserId);

        user.PromoteToAdmin();
        await userRepository.UpdateAsync(user, ct);
        return true;
    }
}
