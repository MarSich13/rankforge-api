using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.TrainingTasks;

public record ListTrainingTasksQuery(TrainingUserContext User, string Culture)
    : IRequest<IReadOnlyList<TrainingTaskDto>>;

public record GetTrainingTaskQuery(Guid Id, TrainingUserContext User, string Culture)
    : IRequest<TrainingResult<TrainingTaskDto>>;

public record CreateTrainingTaskCommand(TrainingTaskCreateDto Dto, TrainingUserContext User, string Culture)
    : IRequest<TrainingResult<TrainingTaskDto>>;

public record UpdateTrainingTaskCommand(Guid Id, TrainingTaskUpdateDto Dto, TrainingUserContext User, string Culture)
    : IRequest<TrainingResult<TrainingTaskDto>>;

public record DeleteTrainingTaskCommand(Guid Id, TrainingUserContext User)
    : IRequest<TrainingResult<Unit>>;

public record SubmitTrainingTaskCommand(Guid Id, TaskSubmissionCreateDto Dto, TrainingUserContext User)
    : IRequest<TrainingResult<TaskSubmissionDto>>;
