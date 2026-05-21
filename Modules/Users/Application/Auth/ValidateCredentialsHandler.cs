using App.DTO.v1;
using MediatR;

namespace App.Modules.Users.Application.Auth;

internal sealed class ValidateCredentialsHandler(IAuthService authService) : IRequestHandler<ValidateCredentialsQuery, UserDto?>
{
    public Task<UserDto?> Handle(ValidateCredentialsQuery request, CancellationToken cancellationToken) =>
        authService.ValidateCredentialsAsync(request.Email, request.Password);
}
