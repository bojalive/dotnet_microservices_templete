using AuthService.Application.Queries;
using AuthService.Domain.Repositories;
using MediatR;

namespace AuthService.Application.Handlers;

public class GetAllUsersQueryHandler(IUserRepository repository)
    : IRequestHandler<GetAllUsersQuery, PagedUsers>
{
    public async Task<PagedUsers> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        var (items, total) = await repository.GetAllAsync(request.Page, request.PageSize, request.Search, ct);
        var dtos = items.Select(u => new AdminUserDto(
            u.Id, u.Email, u.FirstName, u.LastName, u.Role, u.IsActive, u.LastLoginAt, u.CreatedAt));
        return new PagedUsers(dtos, total, request.Page, request.PageSize);
    }
}
