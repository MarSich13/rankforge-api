using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.GameplaySubmissions;

internal sealed class ListGameplaySubmissionsHandler(IGameplaySubmissionService gameplaySubmissionService)
    : IRequestHandler<ListGameplaySubmissionsQuery, IReadOnlyList<GameplaySubmissionDto>>
{
    public Task<IReadOnlyList<GameplaySubmissionDto>> Handle(ListGameplaySubmissionsQuery request, CancellationToken cancellationToken) =>
        gameplaySubmissionService.GetAllAsync(request.User);
}

internal sealed class GetGameplaySubmissionHandler(IGameplaySubmissionService gameplaySubmissionService)
    : IRequestHandler<GetGameplaySubmissionQuery, TrainingResult<GameplaySubmissionDto>>
{
    public Task<TrainingResult<GameplaySubmissionDto>> Handle(GetGameplaySubmissionQuery request, CancellationToken cancellationToken) =>
        gameplaySubmissionService.GetAsync(request.Id, request.User);
}

internal sealed class CreateGameplaySubmissionHandler(IGameplaySubmissionService gameplaySubmissionService)
    : IRequestHandler<CreateGameplaySubmissionCommand, TrainingResult<GameplaySubmissionDto>>
{
    public Task<TrainingResult<GameplaySubmissionDto>> Handle(CreateGameplaySubmissionCommand request, CancellationToken cancellationToken) =>
        gameplaySubmissionService.CreateAsync(request.Dto, request.User);
}

internal sealed class UpdateGameplaySubmissionHandler(IGameplaySubmissionService gameplaySubmissionService)
    : IRequestHandler<UpdateGameplaySubmissionCommand, TrainingResult<GameplaySubmissionDto>>
{
    public Task<TrainingResult<GameplaySubmissionDto>> Handle(UpdateGameplaySubmissionCommand request, CancellationToken cancellationToken) =>
        gameplaySubmissionService.UpdateAsync(request.Id, request.Dto, request.User);
}

internal sealed class DeleteGameplaySubmissionHandler(IGameplaySubmissionService gameplaySubmissionService)
    : IRequestHandler<DeleteGameplaySubmissionCommand, TrainingResult<Unit>>
{
    public Task<TrainingResult<Unit>> Handle(DeleteGameplaySubmissionCommand request, CancellationToken cancellationToken) =>
        gameplaySubmissionService.DeleteAsync(request.Id, request.User);
}
