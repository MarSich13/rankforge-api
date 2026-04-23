using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF;

public static class AppDataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();
        if (await db.AppUsers.AnyAsync()) return;

        var admin = new AppUser { Email = "admin@rankforge.local", DisplayName = "RankForge Admin", Role = AppRoles.Admin, PasswordHash = PasswordHasher.Hash("Pass.123") };
        var coach = new AppUser { Email = "coach@rankforge.local", DisplayName = "Coach Nova", Role = AppRoles.Coach, CurrentRank = "Immortal", PasswordHash = PasswordHasher.Hash("Pass.123") };
        var student = new AppUser { Email = "student@rankforge.local", DisplayName = "Student Ace", Role = AppRoles.Student, CurrentRank = "Gold II", PasswordHash = PasswordHasher.Hash("Pass.123") };
        var game = new Game { Slug = "valorant", Name = { En = "Valorant", Et = "Valorant", Ru = "Valorant" } };
        var program = new CoachingProgram
        {
            Game = game,
            Coach = coach,
            Level = CoachingLevel.Intermediate,
            Price = 49,
            Title = { En = "Aim and Decision Forge", Et = "Sihiku ja otsuste treening", Ru = "Тренировка аима и решений" },
            Description = "A structured four-week program focused on aim routines, VOD review, and ranked decision making."
        };
        var enrollment = new Enrollment { Student = student, CoachingProgram = program, Status = EnrollmentStatus.Active };

        db.AddRange(admin, coach, student, game, program, enrollment);
        db.AddRange(
            new Lesson { CoachingProgram = program, Title = { En = "Crosshair Placement", Et = "Sihiku paigutus", Ru = "Положение прицела" }, Content = "Keep your crosshair at head height and pre-aim common contact points." },
            new TrainingTask { Enrollment = enrollment, Title = { En = "30 minute deathmatch routine", Et = "30 minuti deathmatch", Ru = "30 минут deathmatch" }, Instructions = "Complete two focused deathmatches and write down three repeated mistakes.", DueAtUtc = DateTime.UtcNow.AddDays(3) },
            new GameplaySubmission { Enrollment = enrollment, VideoUrl = "https://example.com/demo-vod", Notes = "Bind loss on defense, struggled with retakes." },
            new RankProgress { Student = student, Game = game, RankName = "Gold II", Rating = 62 },
            new Conversation { Student = student, Coach = coach, Messages = { new Message { Sender = coach, Body = "Upload your next ranked VOD after the warmup block." } } });

        await db.SaveChangesAsync();
    }
}
