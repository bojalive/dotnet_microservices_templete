using MediatR;

namespace UserService.Application.Queries;

public record UserProfileDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? AvatarUrl,
    string? PhoneNumber,
    string? Bio,
    DateTime CreatedAt
);

public record PagedResult<T>(IEnumerable<T> Items, int TotalCount, int Page, int PageSize);

public record GetUsersQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<UserProfileDto>>;

public record GetUserByIdQuery(Guid UserId) : IRequest<UserProfileDto?>;
