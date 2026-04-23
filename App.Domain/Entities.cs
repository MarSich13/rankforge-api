using App.Domain.Common;

namespace App.Domain;

public enum CoachingLevel { Beginner = 1, Intermediate = 2, Advanced = 3 }
public enum EnrollmentStatus { Pending = 1, Active = 2, Completed = 3, Cancelled = 4 }
public enum SubmissionStatus { Submitted = 1, Reviewed = 2, Accepted = 3, NeedsWork = 4 }

public class AppUser : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = AppRoles.Student;
    public string? CurrentRank { get; set; }
    public ICollection<CoachingProgram> CoachingPrograms { get; set; } = new List<CoachingProgram>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public class RefreshToken : BaseEntity
{
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Guid AppUserId { get; set; }
    public AppUser AppUser { get; set; } = default!;
}

public class Game : BaseEntity
{
    public LangStr Name { get; set; } = new();
    public string Slug { get; set; } = string.Empty;
    public ICollection<CoachingProgram> CoachingPrograms { get; set; } = new List<CoachingProgram>();
}

public class CoachingProgram : BaseEntity
{
    public LangStr Title { get; set; } = new();
    public string Description { get; set; } = string.Empty;
    public CoachingLevel Level { get; set; } = CoachingLevel.Beginner;
    public decimal Price { get; set; }
    public Guid GameId { get; set; }
    public Game Game { get; set; } = default!;
    public Guid CoachId { get; set; }
    public AppUser Coach { get; set; } = default!;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}

public class Enrollment : BaseEntity
{
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    public Guid StudentId { get; set; }
    public AppUser Student { get; set; } = default!;
    public Guid CoachingProgramId { get; set; }
    public CoachingProgram CoachingProgram { get; set; } = default!;
}

public class Lesson : BaseEntity
{
    public LangStr Title { get; set; } = new();
    public string Content { get; set; } = string.Empty;
    public DateTime? ScheduledAtUtc { get; set; }
    public Guid CoachingProgramId { get; set; }
    public CoachingProgram CoachingProgram { get; set; } = default!;
}

public class TrainingTask : BaseEntity
{
    public LangStr Title { get; set; } = new();
    public string Instructions { get; set; } = string.Empty;
    public DateTime? DueAtUtc { get; set; }
    public Guid EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = default!;
    public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
}

public class TaskSubmission : BaseEntity
{
    public string Notes { get; set; } = string.Empty;
    public string? CoachFeedback { get; set; }
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;
    public Guid TrainingTaskId { get; set; }
    public TrainingTask TrainingTask { get; set; } = default!;
    public Guid? ReviewedByCoachId { get; set; }
    public AppUser? ReviewedByCoach { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}

public class GameplaySubmission : BaseEntity
{
    public string VideoUrl { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;
    public Guid EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = default!;
    public GameplayReview? Review { get; set; }
}

public class GameplayReview : BaseEntity
{
    public string Feedback { get; set; } = string.Empty;
    public string? ReviewVideoUrl { get; set; }
    public Guid GameplaySubmissionId { get; set; }
    public GameplaySubmission GameplaySubmission { get; set; } = default!;
    public Guid CoachId { get; set; }
    public AppUser Coach { get; set; } = default!;
}

public class RankProgress : BaseEntity
{
    public string RankName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateOnly RecordedOn { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public Guid StudentId { get; set; }
    public AppUser Student { get; set; } = default!;
    public Guid GameId { get; set; }
    public Game Game { get; set; } = default!;
}

public class Conversation : BaseEntity
{
    public Guid StudentId { get; set; }
    public AppUser Student { get; set; } = default!;
    public Guid CoachId { get; set; }
    public AppUser Coach { get; set; } = default!;
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}

public class Message : BaseEntity
{
    public string Body { get; set; } = string.Empty;
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = default!;
    public Guid SenderId { get; set; }
    public AppUser Sender { get; set; } = default!;
}
