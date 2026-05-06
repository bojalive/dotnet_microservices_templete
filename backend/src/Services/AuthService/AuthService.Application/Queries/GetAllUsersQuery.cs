using MediatR;

namespace AuthService.Application.Queries;

public record AdminUserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    bool IsActive,
    DateTime? LastLoginAt,
    DateTime CreatedAt);

public record PagedUsers(IEnumerable<AdminUserDto> Items, int TotalCount, int Page, int PageSize);

public record GetAllUsersQuery(int Page = 1, int PageSize = 20, string? Search = null) : IRequest<PagedUsers>;
