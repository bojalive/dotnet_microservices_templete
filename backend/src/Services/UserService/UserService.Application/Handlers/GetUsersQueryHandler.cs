using MediatR;
using UserService.Application.Queries;
using UserService.Domain.Repositories;

namespace UserService.Application.Handlers;

public class GetUsersQueryHandler(IUserProfileRepository repository)
    : IRequestHandler<GetUsersQuery, PagedResult<UserProfileDto>>
{
    public async Task<PagedResult<UserProfileDto>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var (items, total) = await repository.GetAllAsync(request.Page, request.PageSize, ct);
        var dtos = items.Select(u => new UserProfileDto(
            u.Id, u.Email, u.FirstName, u.LastName,
            u.AvatarUrl, u.PhoneNumber, u.Bio, u.CreatedAt
        ));
        return new PagedResult<UserProfileDto>(dtos, total, request.Page, request.PageSize);
    }
}

public class GetUserByIdQueryHandler(IUserProfileRepository repository)
    : IRequestHandler<GetUserByIdQuery, UserProfileDto?>
{
    public async Task<UserProfileDto?> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await repository.GetByIdAsync(request.UserId, ct);
        if (user is null) return null;
        return new UserProfileDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.AvatarUrl, user.PhoneNumber, user.Bio, user.CreatedAt
        );
    }
}
