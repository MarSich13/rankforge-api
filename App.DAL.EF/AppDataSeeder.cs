using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF;

public static class AppDataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();
        if (await db.AppUsers.AnyAsync()) return;

        var admin = new AppUser
        {
            Email = "admin@rankforge.local",
            DisplayName = "RankForge Admin",
            Role = AppRoles.Admin,
            PasswordHash = PasswordHasher.Hash("Pass.123")
        };

        var coach = new AppUser
        {
            Email = "coach@rankforge.local",
            DisplayName = "Coach Nova",
            Role = AppRoles.Coach,
            CurrentRank = "Immortal",
            PasswordHash = PasswordHasher.Hash("Pass.123")
        };

        var coachTwo = new AppUser
        {
            Email = "coach2@rankforge.local",
            DisplayName = "Coach Ember",
            Role = AppRoles.Coach,
            CurrentRank = "Ascendant",
            PasswordHash = PasswordHasher.Hash("Pass.123")
        };

        var student = new AppUser
        {
            Email = "student@rankforge.local",
            DisplayName = "Student Ace",
            Role = AppRoles.Student,
            CurrentRank = "Gold II",
            PasswordHash = PasswordHasher.Hash("Pass.123")
        };

        var studentTwo = new AppUser
        {
            Email = "student2@rankforge.local",
            DisplayName = "Student Blaze",
            Role = AppRoles.Student,
            CurrentRank = "Silver III",
            PasswordHash = PasswordHasher.Hash("Pass.123")
        };

        var game = new Game
        {
            Slug = "valorant",
            Name = { En = "Valorant", Et = "Valorant", Ru = "Valorant" }
        };

        var program = new CoachingProgram
        {
            Game = game,
            Coach = coach,
            Level = CoachingLevel.Intermediate,
            Price = 49,
            Title = { En = "Aim and Decision Forge", Et = "Sihiku ja otsuste treening", Ru = "Aim and Decision Forge" },
            Description = "A structured four-week program focused on aim routines, VOD review, and ranked decision making."
        };

        var secondProgram = new CoachingProgram
        {
            Game = game,
            Coach = coachTwo,
            Level = CoachingLevel.Beginner,
            Price = 35,
            Title = { En = "Foundations Bootcamp", Et = "Aluste bootcamp", Ru = "Foundations Bootcamp" },
            Description = "A beginner-friendly program focused on mechanics, map awareness, and simple ranked routines."
        };

        var enrollment = new Enrollment
        {
            Student = student,
            CoachingProgram = program,
            Status = EnrollmentStatus.Active
        };

        var secondEnrollment = new Enrollment
        {
            Student = studentTwo,
            CoachingProgram = secondProgram,
            Status = EnrollmentStatus.Active
        };

        db.AddRange(admin, coach, coachTwo, student, studentTwo, game, program, secondProgram, enrollment, secondEnrollment);
        db.AddRange(
            new Lesson
            {
                CoachingProgram = program,
                Title = { En = "Crosshair Placement", Et = "Sihiku paigutus", Ru = "Crosshair Placement" },
                Content = "Keep your crosshair at head height and pre-aim common contact points."
            },
            new Lesson
            {
                CoachingProgram = secondProgram,
                Title = { En = "Warmup Blocks", Et = "Soojendusplokid", Ru = "Warmup Blocks" },
                Content = "Start each session with a short aim routine and one focused deathmatch."
            },
            new TrainingTask
            {
                Enrollment = enrollment,
                Title = { En = "30 minute deathmatch routine", Et = "30 minuti deathmatch", Ru = "30 minute deathmatch routine" },
                Instructions = "Complete two focused deathmatches and write down three repeated mistakes.",
                DueAtUtc = DateTime.UtcNow.AddDays(3)
            },
            new TrainingTask
            {
                Enrollment = secondEnrollment,
                Title = { En = "Utility basics review", Et = "Vordle oskuste kasutust", Ru = "Utility basics review" },
                Instructions = "Watch one VOD, list three utility mistakes, and suggest a safer default setup.",
                DueAtUtc = DateTime.UtcNow.AddDays(5)
            },
            new GameplaySubmission
            {
                Enrollment = enrollment,
                VideoUrl = "https://example.com/demo-vod",
                Notes = "Bind loss on defense, struggled with retakes."
            },
            new GameplaySubmission
            {
                Enrollment = secondEnrollment,
                VideoUrl = "https://example.com/demo-vod-2",
                Notes = "Split attack rounds felt rushed and utility timing was weak."
            },
            new RankProgress
            {
                Student = student,
                Game = game,
                RankName = "Gold II",
                Rating = 62
            },
            new RankProgress
            {
                Student = studentTwo,
                Game = game,
                RankName = "Silver III",
                Rating = 41
            },
            new Conversation
            {
                Student = student,
                Coach = coach,
                Messages =
                {
                    new Message
                    {
                        Sender = coach,
                        Body = "Upload your next ranked VOD after the warmup block."
                    }
                }
            },
            new Conversation
            {
                Student = studentTwo,
                Coach = coachTwo,
                Messages =
                {
                    new Message
                    {
                        Sender = coachTwo,
                        Body = "Start with the warmup routine before your next ranked session."
                    }
                }
            });

        await db.SaveChangesAsync();
    }
}
