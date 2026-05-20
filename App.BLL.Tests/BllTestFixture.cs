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

    public async Task<Lesson> CreateLessonAsync(Guid programId)
    {
        var lesson = new Lesson
        {
            CoachingProgramId = programId,
            Content = "Review core concepts.",
            ScheduledAtUtc = DateTime.UtcNow.AddDays(1)
        };
        lesson.Title.En = "Concepts";
        lesson.Title.Et = "Concepts ET";
        lesson.Title.Ru = "Concepts RU";
        DbContext.Lessons.Add(lesson);
        await DbContext.SaveChangesAsync();
        return lesson;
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

    public async Task<TrainingTask> CreateTrainingTaskWithSubmissionAsync(Guid enrollmentId)
    {
        var task = new TrainingTask
        {
            EnrollmentId = enrollmentId,
            Instructions = "Practice and submit notes.",
            DueAtUtc = DateTime.UtcNow.AddDays(2)
        };
        task.Title.En = "Practice";
        task.Title.Et = "Practice ET";
        task.Title.Ru = "Practice RU";
        DbContext.TrainingTasks.Add(task);
        await DbContext.SaveChangesAsync();

        DbContext.TaskSubmissions.Add(new TaskSubmission
        {
            TrainingTaskId = task.Id,
            Notes = "Completed."
        });
        await DbContext.SaveChangesAsync();
        return task;
    }

    public async Task<GameplaySubmission> CreateGameplaySubmissionWithReviewAsync(Guid enrollmentId, Guid coachId)
    {
        var submission = new GameplaySubmission
        {
            EnrollmentId = enrollmentId,
            VideoUrl = "https://example.com/replay",
            Notes = "Please review."
        };
        DbContext.GameplaySubmissions.Add(submission);
        await DbContext.SaveChangesAsync();

        DbContext.GameplayReviews.Add(new GameplayReview
        {
            GameplaySubmissionId = submission.Id,
            CoachId = coachId,
            Feedback = "Good progress."
        });
        await DbContext.SaveChangesAsync();
        return submission;
    }

    public async ValueTask DisposeAsync()
    {
        await DbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
