using MediatR;

namespace App.Modules.Users.Application.Auth;

internal sealed class LoginHandler(IAuthService authService) : IRequestHandler<LoginCommand, AuthResult>
{
    public Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken) =>
        authService.LoginAsync(request.Dto);
}
