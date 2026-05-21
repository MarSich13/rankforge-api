using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.GameplayReviews;

public interface IGameplayReviewService
{
    Task<IReadOnlyList<GameplayReviewDto>> GetAllAsync(TrainingUserContext user);
    Task<TrainingResult<GameplayReviewDto>> GetAsync(Guid id, TrainingUserContext user);
    Task<TrainingResult<GameplayReviewDto>> CreateAsync(GameplayReviewCreateDto dto, TrainingUserContext user);
    Task<TrainingResult<GameplayReviewDto>> UpdateAsync(Guid id, GameplayReviewUpdateDto dto, TrainingUserContext user);
    Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user);
}
