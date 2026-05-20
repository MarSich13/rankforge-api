namespace App.Modules.Training.Application;

public enum TrainingResultStatus
{
    Success,
    NotFound,
    Forbidden,
    Conflict
}

public sealed record TrainingResult<T>(TrainingResultStatus Status, T? Value = default, string? Message = null)
{
    public static TrainingResult<T> Success(T value) => new(TrainingResultStatus.Success, value);
    public static TrainingResult<T> NotFound(string? message = null) => new(TrainingResultStatus.NotFound, default, message);
    public static TrainingResult<T> Forbidden() => new(TrainingResultStatus.Forbidden);
    public static TrainingResult<T> Conflict(string message) => new(TrainingResultStatus.Conflict, default, message);
}
