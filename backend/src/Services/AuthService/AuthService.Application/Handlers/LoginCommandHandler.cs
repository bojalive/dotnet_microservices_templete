using AuthService.Application.Commands;
using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Exceptions;
using AuthService.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Handlers;

public class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordService passwordService,
    ITokenService tokenService,
    ILogger<LoginCommandHandler> logger
) : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, ct)
            ?? throw new InvalidCredentialsException();

        if (!passwordService.VerifyPassword(request.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        if (!user.IsActive)
            throw new AccountDeactivatedException();

        user.RecordLogin();
        await userRepository.UpdateAsync(user, ct);

        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();

        logger.LogInformation("User {UserId} authenticated successfully", user.Id);

        return new AuthResponse(
            accessToken,
            refreshToken,
            tokenService.GetAccessTokenExpiry(),
            new UserProfileDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.LastLoginAt, user.CreatedAt)
        );
    }
}
