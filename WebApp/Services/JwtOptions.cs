namespace WebApp.Services;

public class JwtOptions
{
    public string Issuer { get; set; } = "RankForge";
    public string Audience { get; set; } = "RankForgeClient";
    public string SigningKey { get; set; } = "dev-only-change-this-signing-key-to-a-long-secret";
    public int AccessTokenMinutes { get; set; } = 30;
    public int RefreshTokenDays { get; set; } = 14;
}
