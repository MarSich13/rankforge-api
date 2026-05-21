using MediatR;

namespace App.Modules.Users.Application.Auth;

internal sealed class RegisterHandler(IAuthService authService) : IRequestHandler<RegisterCommand, AuthResult>
{
    public Task<AuthResult> Handle(RegisterCommand request, CancellationToken cancellationToken) =>
        authService.RegisterAsync(request.Dto);
}
