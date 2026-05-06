using MediatR;
using UserService.Application.Commands;
using UserService.Application.Queries;
using UserService.Domain.Repositories;

namespace UserService.Application.Handlers;

public class UpdateUserCommandHandler(IUserProfileRepository repository)
    : IRequestHandler<UpdateUserCommand, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var profile = await repository.GetByIdAsync(request.UserId, ct)
            ?? throw new KeyNotFoundException($"UserProfile '{request.UserId}' not found.");

        profile.Update(request.FirstName, request.LastName, request.PhoneNumber, request.Bio, request.AvatarUrl);
        await repository.UpdateAsync(profile, ct);

        return new UserProfileDto(
            profile.Id, profile.Email, profile.FirstName, profile.LastName,
            profile.AvatarUrl, profile.PhoneNumber, profile.Bio, profile.CreatedAt
        );
    }
}
