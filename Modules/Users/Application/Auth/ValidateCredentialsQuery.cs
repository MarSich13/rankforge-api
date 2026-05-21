using App.DTO.v1;
using MediatR;

namespace App.Modules.Users.Application.Auth;

public sealed record ValidateCredentialsQuery(string Email, string Password) : IRequest<UserDto?>;
