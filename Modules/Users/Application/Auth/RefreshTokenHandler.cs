using MediatR;

namespace App.Modules.Users.Application.Auth;

internal sealed class RefreshTokenHandler(IAuthService authService) : IRequestHandler<RefreshTokenCommand, AuthResult>
{
    public Task<AuthResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken) =>
        authService.RefreshAsync(request.Dto);
}
