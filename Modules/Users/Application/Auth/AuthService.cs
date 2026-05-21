using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace App.Modules.Users.Application.Auth;

internal sealed class AuthService(AppDbContext db, TokenService tokenService, IOptions<JwtOptions> jwtOptions) : IAuthService
{
    public async Task<AuthResult> RegisterAsync(RegisterDto dto)
    {
        if (await db.AppUsers.AnyAsync(x => x.Email == dto.Email.ToLower()))
        {
            return AuthResult.Conflict("Email is already registered.");
        }

        var role = dto.Role is AppRoles.Coach or AppRoles.Student ? dto.Role : AppRoles.Student;
        var user = new AppUser
        {
            Email = dto.Email.ToLowerInvariant(),
            DisplayName = dto.DisplayName,
            Role = role,
            PasswordHash = PasswordHasher.Hash(dto.Password)
        };
        db.AppUsers.Add(user);
        await db.SaveChangesAsync();

        return AuthResult.Success(await CreateResponseAsync(user));
    }

    public async Task<AuthResult> LoginAsync(LoginDto dto)
    {
        var user = await FindUserByCredentialsAsync(dto.Email, dto.Password);
        return user is null
            ? AuthResult.Unauthorized("Invalid email or password.")
            : AuthResult.Success(await CreateResponseAsync(user));
    }

    public async Task<AuthResult> RefreshAsync(RefreshTokenDto dto)
    {
        var user = await tokenService.ConsumeRefreshTokenAsync(db, dto.RefreshToken);
        return user is null
            ? AuthResult.Unauthorized("Invalid refresh token.")
            : AuthResult.Success(await CreateResponseAsync(user));
    }

    public async Task<UserDto?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await FindUserByCredentialsAsync(email, password);
        return user is null ? null : ToUserDto(user);
    }

    private async Task<AuthResponseDto> CreateResponseAsync(AppUser user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(jwtOptions.Value.AccessTokenMinutes);
        return new AuthResponseDto(
            tokenService.CreateAccessToken(user, expiresAt),
            await tokenService.CreateRefreshTokenAsync(db, user),
            expiresAt,
            ToUserDto(user));
    }

    private async Task<AppUser?> FindUserByCredentialsAsync(string email, string password)
    {
        var user = await db.AppUsers.FirstOrDefaultAsync(x => x.Email == email.ToLower());
        return user is null || !PasswordHasher.Verify(password, user.PasswordHash) ? null : user;
    }

    private static UserDto ToUserDto(AppUser user) => new(user.Id, user.Email, user.DisplayName, user.Role);
}
