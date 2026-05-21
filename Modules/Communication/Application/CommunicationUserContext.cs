namespace App.Modules.Communication.Application;

public sealed record CommunicationUserContext(Guid UserId, bool IsAdmin, bool IsCoach);
