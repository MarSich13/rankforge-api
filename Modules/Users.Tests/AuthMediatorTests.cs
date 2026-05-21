using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using App.Modules.Users.Application.Auth;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace App.Modules.Users.Tests;

public class AuthMediatorTests
{
    [Fact]
    public async Task RegisterCommand_CreatesUserAndReturnsTokens()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();

        var result = await fixture.Mediator.Send(new RegisterCommand(
            new RegisterDto("New.User@RankForge.Test", "New User", "Pass.123", "unexpected-role")));

        Assert.Equal(AuthFailure.None, result.Failure);
        Assert.NotNull(result.Response);
        Assert.Equal("new.user@rankforge.test", result.Response.User.Email);
        Assert.Equal(AppRoles.Student, result.Response.User.Role);
        Assert.False(string.IsNullOrWhiteSpace(result.Response.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(result.Response.RefreshToken));
    }

    [Fact]
    public async Task RegisterCommand_ReturnsConflictForDuplicateEmail()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();
        await fixture.CreateUserAsync(AppRoles.Student, "Existing User");
        var existingEmail = await fixture.DbContext.AppUsers.Select(x => x.Email).SingleAsync();

        var result = await fixture.Mediator.Send(new RegisterCommand(
            new RegisterDto(existingEmail.ToUpperInvariant(), "Existing User", "Pass.123", AppRoles.Student)));

        Assert.Equal(AuthFailure.Conflict, result.Failure);
        Assert.Null(result.Response);
        Assert.Equal("Email is already registered.", result.ErrorMessage);
    }

    [Fact]
    public async Task LoginCommand_ReturnsUnauthorizedForInvalidPassword()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();
        var user = await fixture.CreateUserAsync(AppRoles.Coach, "Coach User");

        var result = await fixture.Mediator.Send(new LoginCommand(new LoginDto(user.Email, "wrong-password")));

        Assert.Equal(AuthFailure.Unauthorized, result.Failure);
        Assert.Null(result.Response);
    }

    [Fact]
    public async Task LoginCommand_ReturnsTokensForValidCredentials()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();
        var user = await fixture.CreateUserAsync(AppRoles.Coach, "Coach User");

        var result = await fixture.Mediator.Send(new LoginCommand(new LoginDto(user.Email.ToUpperInvariant(), "Pass.123")));

        Assert.Equal(AuthFailure.None, result.Failure);
        Assert.NotNull(result.Response);
        Assert.Equal(user.Id, result.Response.User.Id);
        Assert.False(string.IsNullOrWhiteSpace(result.Response.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(result.Response.RefreshToken));
    }

    [Fact]
    public async Task RefreshTokenCommand_ConsumesRefreshTokenAndReturnsNewPair()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();
        var user = await fixture.CreateUserAsync(AppRoles.Student, "Student User");
        var login = await fixture.Mediator.Send(new LoginCommand(new LoginDto(user.Email, "Pass.123")));
        var refreshToken = login.Response!.RefreshToken;

        var refresh = await fixture.Mediator.Send(new RefreshTokenCommand(new RefreshTokenDto(refreshToken)));

        Assert.Equal(AuthFailure.None, refresh.Failure);
        Assert.NotNull(refresh.Response);
        Assert.NotEqual(refreshToken, refresh.Response.RefreshToken);
        Assert.NotNull(await fixture.DbContext.RefreshTokens.SingleAsync(x => x.TokenHash == TokenService.HashToken(refreshToken) && x.RevokedAtUtc != null));
    }

    [Fact]
    public async Task ValidateCredentialsQuery_ReturnsUserForValidCredentials()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();
        var user = await fixture.CreateUserAsync(AppRoles.Student, "Cookie Login User");

        var result = await fixture.Mediator.Send(new ValidateCredentialsQuery(user.Email, "Pass.123"));

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal(user.DisplayName, result.DisplayName);
    }
}
