using App.DTO.v1;

namespace App.Modules.Users.Application.Users;

internal interface IUserDirectoryService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(string? role);
}
