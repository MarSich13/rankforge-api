using App.DAL.EF;
using App.DTO.v1;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Users.Application.Users;

internal sealed class UserDirectoryService(AppDbContext db) : IUserDirectoryService
{
    public async Task<IReadOnlyList<UserDto>> GetAllAsync(string? role)
    {
        var query = db.AppUsers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(x => x.Role == role);
        }

        return await query
            .OrderBy(x => x.DisplayName)
            .Select(x => new UserDto(x.Id, x.Email, x.DisplayName, x.Role))
            .ToListAsync();
    }
}
