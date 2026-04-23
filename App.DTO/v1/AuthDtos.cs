namespace App.DTO.v1;

public record RegisterDto(string Email, string DisplayName, string Password, string Role);
public record LoginDto(string Email, string Password);
public record RefreshTokenDto(string RefreshToken);
public record AuthResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAtUtc, UserDto User);
public record UserDto(Guid Id, string Email, string DisplayName, string Role);
