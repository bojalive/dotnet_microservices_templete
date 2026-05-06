using AuthService.Application.Commands;
using AuthService.Application.Interfaces;
using AuthService.Domain.Exceptions;
using AuthService.Domain.Repositories;
using MediatR;

namespace AuthService.Application.Handlers;

public class ChangePasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordService passwordService
) : IRequestHandler<ChangePasswordCommand, bool>
{
    public async Task<bool> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, ct)
            ?? throw new UserNotFoundException(request.UserId);

        if (!passwordService.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            throw new InvalidCredentialsException();

        var newHash = passwordService.HashPassword(request.NewPassword);
        user.ChangePassword(newHash);
        await userRepository.UpdateAsync(user, ct);
        return true;
    }
}
