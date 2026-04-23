using Asp.Versioning;
using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController(AppDbContext db, TokenService tokenService, IOptions<JwtOptions> jwtOptions) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (await db.AppUsers.AnyAsync(x => x.Email == dto.Email.ToLower()))
        {
            return Conflict("Email is already registered.");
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
        return await CreateResponse(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await db.AppUsers.FirstOrDefaultAsync(x => x.Email == dto.Email.ToLower());
        if (user is null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid email or password.");
        }

        return await CreateResponse(user);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshTokenDto dto)
    {
        var user = await tokenService.ConsumeRefreshTokenAsync(db, dto.RefreshToken);
        return user is null ? Unauthorized("Invalid refresh token.") : await CreateResponse(user);
    }

    private async Task<AuthResponseDto> CreateResponse(AppUser user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(jwtOptions.Value.AccessTokenMinutes);
        return new AuthResponseDto(
            tokenService.CreateAccessToken(user, expiresAt),
            await tokenService.CreateRefreshTokenAsync(db, user),
            expiresAt,
            new UserDto(user.Id, user.Email, user.DisplayName, user.Role));
    }
}
