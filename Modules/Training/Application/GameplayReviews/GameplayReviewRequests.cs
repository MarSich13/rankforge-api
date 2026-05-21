using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.GameplayReviews;

public record ListGameplayReviewsQuery(TrainingUserContext User) : IRequest<IReadOnlyList<GameplayReviewDto>>;
public record GetGameplayReviewQuery(Guid Id, TrainingUserContext User) : IRequest<TrainingResult<GameplayReviewDto>>;
public record CreateGameplayReviewCommand(GameplayReviewCreateDto Dto, TrainingUserContext User) : IRequest<TrainingResult<GameplayReviewDto>>;
public record UpdateGameplayReviewCommand(Guid Id, GameplayReviewUpdateDto Dto, TrainingUserContext User) : IRequest<TrainingResult<GameplayReviewDto>>;
public record DeleteGameplayReviewCommand(Guid Id, TrainingUserContext User) : IRequest<TrainingResult<Unit>>;
