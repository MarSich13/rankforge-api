using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.GameplaySubmissions;

internal interface IGameplaySubmissionService
{
    Task<IReadOnlyList<GameplaySubmissionDto>> GetAllAsync(TrainingUserContext user);
    Task<TrainingResult<GameplaySubmissionDto>> GetAsync(Guid id, TrainingUserContext user);
    Task<TrainingResult<GameplaySubmissionDto>> CreateAsync(GameplaySubmissionCreateDto dto, TrainingUserContext user);
    Task<TrainingResult<GameplaySubmissionDto>> UpdateAsync(Guid id, GameplaySubmissionUpdateDto dto, TrainingUserContext user);
    Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user);
}
