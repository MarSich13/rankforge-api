using App.DAL.EF;
using App.Domain;
using App.Modules.Users;
using App.Modules.Users.Application.Auth;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace App.Modules.Users.Tests;

internal sealed class UsersModuleTestFixture : IAsyncDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly SqliteConnection _connection;

    private UsersModuleTestFixture(SqliteConnection connection, AppDbContext dbContext, ServiceProvider serviceProvider)
    {
        _connection = connection;
        DbContext = dbContext;
        _serviceProvider = serviceProvider;
    }

    public AppDbContext DbContext { get; }

    public IMediator Mediator => _serviceProvider.GetRequiredService<IMediator>();

    public static async Task<UsersModuleTestFixture> CreateAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var dbContext = new AppDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();

        var services = new ServiceCollection();
        services.AddSingleton(dbContext);
        services.AddSingleton<IOptions<JwtOptions>>(Options.Create(new JwtOptions
        {
            Issuer = "RankForge.Tests",
            Audience = "RankForge.Tests.Client",
            SigningKey = "test-signing-key-with-enough-length-for-hmac",
            AccessTokenMinutes = 30,
            RefreshTokenDays = 14
        }));
        services.AddUsersModule();

        return new UsersModuleTestFixture(connection, dbContext, services.BuildServiceProvider());
    }

    public async Task<AppUser> CreateUserAsync(string role, string displayName, string password = "Pass.123")
    {
        var user = new AppUser
        {
            Email = $"{displayName.Replace(" ", ".", StringComparison.Ordinal).ToLowerInvariant()}-{Guid.NewGuid():N}@rankforge.test",
            DisplayName = displayName,
            PasswordHash = PasswordHasher.Hash(password),
            Role = role
        };
        DbContext.AppUsers.Add(user);
        await DbContext.SaveChangesAsync();
        return user;
    }

    public async ValueTask DisposeAsync()
    {
        await _serviceProvider.DisposeAsync();
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
