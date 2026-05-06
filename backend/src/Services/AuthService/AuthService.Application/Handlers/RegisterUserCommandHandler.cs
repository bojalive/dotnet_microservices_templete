using AuthService.Application.Commands;
using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Exceptions;
using AuthService.Domain.Repositories;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace AuthService.Application.Handlers;

public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IPasswordService passwordService,
    ITokenService tokenService,
    IPublishEndpoint publishEndpoint,
    ILogger<RegisterUserCommandHandler> logger
) : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken ct)
    {
        logger.LogInformation("Registering new user with email {Email}", request.Email);

        if (await userRepository.ExistsAsync(request.Email, ct))
            throw new UserAlreadyExistsException(request.Email);

        var passwordHash = passwordService.HashPassword(request.Password);
        var user = User.Create(request.Email, request.FirstName, request.LastName, passwordHash);

        await userRepository.AddAsync(user, ct);

        await publishEndpoint.Publish(new UserRegisteredEvent(
            user.Id, user.Email, user.FirstName, user.LastName, DateTime.UtcNow
        ), ct);

        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();

        logger.LogInformation("User {UserId} registered successfully", user.Id);

        return new AuthResponse(
            accessToken,
            refreshToken,
            tokenService.GetAccessTokenExpiry(),
            MapToDto(user)
        );
    }

    private static UserProfileDto MapToDto(User user) =>
        new(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.LastLoginAt, user.CreatedAt);
}
