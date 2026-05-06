using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;
using UserService.Infrastructure.Data;

namespace UserService.Infrastructure.Repositories;

public class UserProfileRepository(UserDbContext context) : IUserProfileRepository
{
    public Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.UserProfiles.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<(IEnumerable<UserProfile> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        var total = await context.UserProfiles.CountAsync(ct);
        var items = await context.UserProfiles
            .Where(u => u.IsActive)
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        context.UserProfiles.AnyAsync(u => u.Id == id, ct);

    public async Task AddAsync(UserProfile profile, CancellationToken ct = default)
    {
        await context.UserProfiles.AddAsync(profile, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(UserProfile profile, CancellationToken ct = default)
    {
        context.UserProfiles.Update(profile);
        await context.SaveChangesAsync(ct);
    }
}
