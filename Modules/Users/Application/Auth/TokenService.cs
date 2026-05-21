using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using App.DAL.EF;
using App.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace App.Modules.Users.Application.Auth;

public class TokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions _options = options.Value;

    public string CreateAccessToken(AppUser user, DateTime expiresAtUtc)
    {
        var header = new Dictionary<string, object> { ["alg"] = "HS256", ["typ"] = "JWT" };
        var payload = new Dictionary<string, object>
        {
            ["iss"] = _options.Issuer,
            ["aud"] = _options.Audience,
            ["sub"] = user.Id.ToString(),
            ["email"] = user.Email,
            ["name"] = user.DisplayName,
            ["role"] = user.Role,
            ["exp"] = new DateTimeOffset(expiresAtUtc).ToUnixTimeSeconds()
        };
        var unsigned = $"{Base64Url(JsonSerializer.SerializeToUtf8Bytes(header))}.{Base64Url(JsonSerializer.SerializeToUtf8Bytes(payload))}";
        return $"{unsigned}.{Sign(unsigned)}";
    }

    public ClaimsPrincipalData? ValidateAccessToken(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3) return null;

        var unsigned = $"{parts[0]}.{parts[1]}";
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Sign(unsigned)), Encoding.UTF8.GetBytes(parts[2])))
        {
            return null;
        }

        var payload = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(Base64UrlDecode(parts[1]));
        if (payload is null) return null;
        if (!payload.TryGetValue("exp", out var exp) || DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()) < DateTimeOffset.UtcNow) return null;
        if (payload["iss"].GetString() != _options.Issuer || payload["aud"].GetString() != _options.Audience) return null;

        return new ClaimsPrincipalData(
            Guid.Parse(payload["sub"].GetString()!),
            payload["email"].GetString()!,
            payload["name"].GetString()!,
            payload["role"].GetString()!);
    }

    public async Task<string> CreateRefreshTokenAsync(AppDbContext db, AppUser user)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken
        {
            AppUserId = user.Id,
            TokenHash = HashToken(token),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_options.RefreshTokenDays)
        });
        await db.SaveChangesAsync();
        return token;
    }

    public async Task<AppUser?> ConsumeRefreshTokenAsync(AppDbContext db, string refreshToken)
    {
        var hash = HashToken(refreshToken);
        var stored = await db.RefreshTokens.Include(x => x.AppUser)
            .FirstOrDefaultAsync(x => x.TokenHash == hash && x.RevokedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow);
        if (stored is null) return null;

        stored.RevokedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return stored.AppUser;
    }

    public static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private string Sign(string value)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_options.SigningKey));
        return Base64Url(hmac.ComputeHash(Encoding.UTF8.GetBytes(value)));
    }

    private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded = padded.PadRight(padded.Length + (4 - padded.Length % 4) % 4, '=');
        return Convert.FromBase64String(padded);
    }
}

public record ClaimsPrincipalData(Guid UserId, string Email, string Name, string Role);
