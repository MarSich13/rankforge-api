using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.GameplaySubmissions;

public record ListGameplaySubmissionsQuery(TrainingUserContext User)
    : IRequest<IReadOnlyList<GameplaySubmissionDto>>;

public record GetGameplaySubmissionQuery(Guid Id, TrainingUserContext User)
    : IRequest<TrainingResult<GameplaySubmissionDto>>;

public record CreateGameplaySubmissionCommand(GameplaySubmissionCreateDto Dto, TrainingUserContext User)
    : IRequest<TrainingResult<GameplaySubmissionDto>>;

public record UpdateGameplaySubmissionCommand(Guid Id, GameplaySubmissionUpdateDto Dto, TrainingUserContext User)
    : IRequest<TrainingResult<GameplaySubmissionDto>>;

public record DeleteGameplaySubmissionCommand(Guid Id, TrainingUserContext User)
    : IRequest<TrainingResult<Unit>>;
