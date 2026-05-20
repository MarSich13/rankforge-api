using App.Domain;
using App.Modules.Users.Application.Users;
using Xunit;

namespace App.Modules.Users.Tests;

public class ListUsersMediatorTests
{
    [Fact]
    public async Task ListUsersQuery_ReturnsUsersOrderedByDisplayName()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();
        await fixture.CreateUserAsync(AppRoles.Student, "Zed Student");
        await fixture.CreateUserAsync(AppRoles.Coach, "Ada Coach");

        var users = await fixture.Mediator.Send(new ListUsersQuery());

        Assert.Equal(new[] { "Ada Coach", "Zed Student" }, users.Select(x => x.DisplayName).ToArray());
    }

    [Fact]
    public async Task ListUsersQuery_FiltersByRole()
    {
        await using var fixture = await UsersModuleTestFixture.CreateAsync();
        await fixture.CreateUserAsync(AppRoles.Student, "Student One");
        await fixture.CreateUserAsync(AppRoles.Coach, "Coach One");

        var users = await fixture.Mediator.Send(new ListUsersQuery(AppRoles.Coach));

        Assert.Single(users);
        Assert.Equal(AppRoles.Coach, users[0].Role);
        Assert.Equal("Coach One", users[0].DisplayName);
    }
}
