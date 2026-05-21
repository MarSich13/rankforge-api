using App.DTO.v1;

namespace App.Modules.Users.Application.Auth;

public sealed record AuthResult(AuthResponseDto? Response, AuthFailure Failure, string? ErrorMessage)
{
    public static AuthResult Success(AuthResponseDto response) => new(response, AuthFailure.None, null);

    public static AuthResult Conflict(string message) => new(null, AuthFailure.Conflict, message);

    public static AuthResult Unauthorized(string message) => new(null, AuthFailure.Unauthorized, message);
}
