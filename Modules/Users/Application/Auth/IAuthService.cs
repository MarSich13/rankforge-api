using App.DTO.v1;

namespace App.Modules.Users.Application.Auth;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterDto dto);

    Task<AuthResult> LoginAsync(LoginDto dto);

    Task<AuthResult> RefreshAsync(RefreshTokenDto dto);

    Task<UserDto?> ValidateCredentialsAsync(string email, string password);
}
