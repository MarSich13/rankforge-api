using System.Security.Claims;
using System.Text.Encodings.Web;
using App.Modules.Users.Application.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace WebApp.Services;

public class JwtAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    TokenService tokenService)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "RankForgeJwt";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var data = tokenService.ValidateAccessToken(header["Bearer ".Length..].Trim());
        if (data is null)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid JWT."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, data.UserId.ToString()),
            new Claim(ClaimTypes.Email, data.Email),
            new Claim(ClaimTypes.Name, data.Name),
            new Claim(ClaimTypes.Role, data.Role)
        };
        var identity = new ClaimsIdentity(claims, SchemeName);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }
}
