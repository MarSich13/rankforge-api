using App.DTO.v1;
using MediatR;

namespace App.Modules.Users.Application.Users;

public sealed record ListUsersQuery(string? Role = null) : IRequest<IReadOnlyList<UserDto>>;
