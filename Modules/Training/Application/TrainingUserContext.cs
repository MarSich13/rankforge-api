namespace App.Modules.Training.Application;

public sealed record TrainingUserContext(Guid UserId, bool IsAdmin, bool IsCoach);
