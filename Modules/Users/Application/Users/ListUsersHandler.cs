using App.DTO.v1;
using MediatR;

namespace App.Modules.Users.Application.Users;

internal sealed class ListUsersHandler(IUserDirectoryService userDirectoryService)
    : IRequestHandler<ListUsersQuery, IReadOnlyList<UserDto>>
{
    public Task<IReadOnlyList<UserDto>> Handle(ListUsersQuery request, CancellationToken cancellationToken) =>
        userDirectoryService.GetAllAsync(request.Role);
}
