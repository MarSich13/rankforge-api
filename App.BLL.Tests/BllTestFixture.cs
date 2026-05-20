using App.DAL.EF;
using App.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Tests;

internal sealed class BllTestFixture : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    private BllTestFixture(SqliteConnection connection, AppDbContext dbContext)
    {
        _connection = connection;
        DbContext = dbContext;
    }

    public AppDbContext DbContext { get; }

    public static async Task<BllTestFixture> CreateAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        var dbContext = new AppDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();

        return new BllTestFixture(connection, dbContext);
    }

    public async Task<AppUser> CreateCoachAsync()
    {
        var coach = new AppUser
        {
            Email = $"coach-{Guid.NewGuid():N}@rankforge.test",
            DisplayName = "Test Coach",
            PasswordHash = "hash",
            Role = AppRoles.Coach
        };
        DbContext.AppUsers.Add(coach);
        await DbContext.SaveChangesAsync();
        return coach;
    }

    public async Task<Game> CreateGameAsync(string slug)
    {
        var game = new Game { Slug = slug };
        game.Name.En = slug.ToUpperInvariant();
        game.Name.Et = $"{slug.ToUpperInvariant()} ET";
        game.Name.Ru = $"{slug.ToUpperInvariant()} RU";
        DbContext.Games.Add(game);
        await DbContext.SaveChangesAsync();
        return game;
    }

    public async Task<CoachingProgram> CreateProgramAsync(Guid gameId, Guid coachId, string title = "Aim training")
    {
        var program = new CoachingProgram
        {
            GameId = gameId,
            CoachId = coachId,
            Description = "Structured coaching plan.",
            Level = CoachingLevel.Beginner,
            Price = 20
        };
        program.Title.En = title;
        program.Title.Et = $"{title} ET";
        program.Title.Ru = $"{title} RU";
        DbContext.CoachingPrograms.Add(program);
        await DbContext.SaveChangesAsync();
        return program;
    }

    public async ValueTask DisposeAsync()
    {
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
