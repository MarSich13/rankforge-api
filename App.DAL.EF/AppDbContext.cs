using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<CoachingProgram> CoachingPrograms => Set<CoachingProgram>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<TrainingTask> TrainingTasks => Set<TrainingTask>();
    public DbSet<TaskSubmission> TaskSubmissions => Set<TaskSubmission>();
    public DbSet<GameplaySubmission> GameplaySubmissions => Set<GameplaySubmission>();
    public DbSet<GameplayReview> GameplayReviews => Set<GameplayReview>();
    public DbSet<RankProgress> RankProgressEntries => Set<RankProgress>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Game>().OwnsOne(x => x.Name);
        modelBuilder.Entity<CoachingProgram>().OwnsOne(x => x.Title);
        modelBuilder.Entity<Lesson>().OwnsOne(x => x.Title);
        modelBuilder.Entity<TrainingTask>().OwnsOne(x => x.Title);

        modelBuilder.Entity<CoachingProgram>()
            .HasOne(x => x.Coach).WithMany(x => x.CoachingPrograms)
            .HasForeignKey(x => x.CoachId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(x => x.Student).WithMany(x => x.Enrollments)
            .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GameplayReview>()
            .HasOne(x => x.GameplaySubmission).WithOne(x => x.Review)
            .HasForeignKey<GameplayReview>(x => x.GameplaySubmissionId);

        modelBuilder.Entity<Conversation>()
            .HasOne(x => x.Student).WithMany()
            .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Conversation>()
            .HasOne(x => x.Coach).WithMany()
            .HasForeignKey(x => x.CoachId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
            .HasOne(x => x.Sender).WithMany()
            .HasForeignKey(x => x.SenderId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskSubmission>()
            .HasOne(x => x.ReviewedByCoach)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByCoachId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RankProgress>()
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RankProgress>()
            .HasOne(x => x.Game)
            .WithMany()
            .HasForeignKey(x => x.GameId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
