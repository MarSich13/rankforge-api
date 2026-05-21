namespace App.Modules.Communication.Application;

public enum CommunicationResultStatus
{
    Success,
    NotFound,
    Forbidden,
    Conflict
}

public sealed record CommunicationResult<T>(CommunicationResultStatus Status, T? Value = default, string? Message = null)
{
    public static CommunicationResult<T> Success(T value) => new(CommunicationResultStatus.Success, value);
    public static CommunicationResult<T> NotFound(string? message = null) => new(CommunicationResultStatus.NotFound, default, message);
    public static CommunicationResult<T> Forbidden() => new(CommunicationResultStatus.Forbidden);
    public static CommunicationResult<T> Conflict(string message) => new(CommunicationResultStatus.Conflict, default, message);
}
