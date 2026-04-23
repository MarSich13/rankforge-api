namespace App.DTO.v1;

public record LangStrDto(string En, string Et, string Ru);
public record GameDto(Guid Id, string Slug, string Name);
public record GameCreateDto(string Slug, LangStrDto Name);
public record CoachingProgramDto(Guid Id, string Title, string Description, string Game, string Coach, string Level, decimal Price);
public record CoachingProgramCreateDto(Guid GameId, Guid CoachId, LangStrDto Title, string Description, string Level, decimal Price);
public record EnrollmentDto(Guid Id, string Student, string Program, string Status);
public record TrainingTaskDto(Guid Id, Guid EnrollmentId, string Title, string Instructions, DateTime? DueAtUtc, int SubmissionCount);
public record TrainingTaskCreateDto(Guid EnrollmentId, LangStrDto Title, string Instructions, DateTime? DueAtUtc);
public record TaskSubmissionDto(Guid Id, Guid TrainingTaskId, string Notes, string Status, DateTime CreatedAtUtc);
public record TaskSubmissionCreateDto(string Notes);
public record GameplaySubmissionDto(Guid Id, Guid EnrollmentId, string VideoUrl, string Notes, string Status, string? Feedback);
public record GameplaySubmissionCreateDto(Guid EnrollmentId, string VideoUrl, string Notes);
public record RankProgressDto(Guid Id, Guid StudentId, Guid GameId, string Game, string RankName, int Rating, DateOnly RecordedOn);
public record MessageDto(Guid Id, Guid SenderId, string Sender, string Body, DateTime CreatedAtUtc);
