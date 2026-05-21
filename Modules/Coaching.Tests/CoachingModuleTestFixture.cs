using App.Contracts.DAL;
using App.DAL.EF;
using App.Domain;
using App.Modules.Coaching;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace App.Modules.Coaching.Tests;

internal sealed class CoachingModuleTestFixture : IAsyncDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly SqliteConnection _connection;

    private CoachingModuleTestFixture(SqliteConnection connection, AppDbContext dbContext, ServiceProvider serviceProvider)
    {
        _connection = connection;
        DbContext = dbContext;
        _serviceProvider = serviceProvider;
    }

    public AppDbContext DbContext { get; }

    public IMediator Mediator => _serviceProvider.GetRequiredService<IMediator>();

    public static async Task<CoachingModuleTestFixture> CreateAsync()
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
        services.AddLogging();
        services.AddScoped<IAppUnitOfWork, AppUnitOfWork>();
        services.AddCoachingModule();

        return new CoachingModuleTestFixture(connection, dbContext, services.BuildServiceProvider());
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

    public async Task<AppUser> CreateStudentAsync()
    {
        var student = new AppUser
        {
            Email = $"student-{Guid.NewGuid():N}@rankforge.test",
            DisplayName = "Test Student",
            PasswordHash = "hash",
            Role = AppRoles.Student
        };
        DbContext.AppUsers.Add(student);
        await DbContext.SaveChangesAsync();
        return student;
    }

    public async Task<Game> CreateGameAsync()
    {
        var game = new Game { Slug = $"game-{Guid.NewGuid():N}" };
        game.Name.En = "Game";
        game.Name.Et = "Game ET";
        game.Name.Ru = "Game RU";
        DbContext.Games.Add(game);
        await DbContext.SaveChangesAsync();
        return game;
    }

    public async Task<CoachingProgram> CreateProgramAsync(Guid gameId, Guid coachId)
    {
        var program = new CoachingProgram
        {
            GameId = gameId,
            CoachId = coachId,
            Description = "Program",
            Level = CoachingLevel.Beginner,
            Price = 10
        };
        program.Title.En = "Program";
        program.Title.Et = "Program ET";
        program.Title.Ru = "Program RU";
        DbContext.CoachingPrograms.Add(program);
        await DbContext.SaveChangesAsync();
        return program;
    }

    public async ValueTask DisposeAsync()
    {
        await _serviceProvider.DisposeAsync();
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
