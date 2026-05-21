namespace App.Modules.Coaching.Application;

public sealed record CoachingUserContext(Guid UserId, bool IsAdmin, bool IsCoach);
