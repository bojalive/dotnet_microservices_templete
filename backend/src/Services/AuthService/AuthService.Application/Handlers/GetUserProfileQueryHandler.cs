using AuthService.Application.DTOs;
using AuthService.Application.Queries;
using AuthService.Domain.Exceptions;
using AuthService.Domain.Repositories;
using MediatR;

namespace AuthService.Application.Handlers;

public class GetUserProfileQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetUserProfileQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetUserProfileQuery request, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, ct)
            ?? throw new UserNotFoundException(request.UserId);

        return new UserProfileDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.Role, user.LastLoginAt, user.CreatedAt
        );
    }
}
