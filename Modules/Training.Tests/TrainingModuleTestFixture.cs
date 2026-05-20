using App.DAL.EF;
using App.Domain;
using App.Modules.Training;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Modules.Training.Tests;

internal sealed class TrainingModuleTestFixture : IAsyncDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly SqliteConnection _connection;

    private TrainingModuleTestFixture(SqliteConnection connection, AppDbContext dbContext, ServiceProvider serviceProvider)
    {
        _connection = connection;
        DbContext = dbContext;
        _serviceProvider = serviceProvider;
    }

    public AppDbContext DbContext { get; }

    public IMediator Mediator => _serviceProvider.GetRequiredService<IMediator>();

    public static async Task<TrainingModuleTestFixture> CreateAsync()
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
        services.AddTrainingModule();

        return new TrainingModuleTestFixture(connection, dbContext, services.BuildServiceProvider());
    }

    public async Task<AppUser> CreateUserAsync(string role)
    {
        var user = new AppUser
        {
            Email = $"{role}-{Guid.NewGuid():N}@rankforge.test",
            DisplayName = $"Test {role}",
            PasswordHash = "hash",
            Role = role
        };
        DbContext.AppUsers.Add(user);
        await DbContext.SaveChangesAsync();
        return user;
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

    public async Task<Enrollment> CreateEnrollmentAsync(Guid studentId, Guid programId)
    {
        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CoachingProgramId = programId,
            Status = EnrollmentStatus.Active
        };
        DbContext.Enrollments.Add(enrollment);
        await DbContext.SaveChangesAsync();
        return enrollment;
    }

    public async ValueTask DisposeAsync()
    {
        await _serviceProvider.DisposeAsync();
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
