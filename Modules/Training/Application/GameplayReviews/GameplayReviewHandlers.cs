using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.GameplayReviews;

internal sealed class ListGameplayReviewsHandler(IGameplayReviewService service)
    : IRequestHandler<ListGameplayReviewsQuery, IReadOnlyList<GameplayReviewDto>>
{
    public Task<IReadOnlyList<GameplayReviewDto>> Handle(ListGameplayReviewsQuery request, CancellationToken cancellationToken) =>
        service.GetAllAsync(request.User);
}

internal sealed class GetGameplayReviewHandler(IGameplayReviewService service)
    : IRequestHandler<GetGameplayReviewQuery, TrainingResult<GameplayReviewDto>>
{
    public Task<TrainingResult<GameplayReviewDto>> Handle(GetGameplayReviewQuery request, CancellationToken cancellationToken) =>
        service.GetAsync(request.Id, request.User);
}

internal sealed class CreateGameplayReviewHandler(IGameplayReviewService service)
    : IRequestHandler<CreateGameplayReviewCommand, TrainingResult<GameplayReviewDto>>
{
    public Task<TrainingResult<GameplayReviewDto>> Handle(CreateGameplayReviewCommand request, CancellationToken cancellationToken) =>
        service.CreateAsync(request.Dto, request.User);
}

internal sealed class UpdateGameplayReviewHandler(IGameplayReviewService service)
    : IRequestHandler<UpdateGameplayReviewCommand, TrainingResult<GameplayReviewDto>>
{
    public Task<TrainingResult<GameplayReviewDto>> Handle(UpdateGameplayReviewCommand request, CancellationToken cancellationToken) =>
        service.UpdateAsync(request.Id, request.Dto, request.User);
}

internal sealed class DeleteGameplayReviewHandler(IGameplayReviewService service)
    : IRequestHandler<DeleteGameplayReviewCommand, TrainingResult<Unit>>
{
    public Task<TrainingResult<Unit>> Handle(DeleteGameplayReviewCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, request.User);
}
