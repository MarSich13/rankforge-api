using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.RankProgressEntries;

public interface IRankProgressService
{
    Task<IReadOnlyList<RankProgressDto>> GetAllAsync(TrainingUserContext user, string culture);
    Task<TrainingResult<RankProgressDto>> GetAsync(Guid id, TrainingUserContext user, string culture);
    Task<TrainingResult<RankProgressDto>> CreateAsync(RankProgressCreateDto dto, TrainingUserContext user, string culture);
    Task<TrainingResult<RankProgressDto>> UpdateAsync(Guid id, RankProgressUpdateDto dto, TrainingUserContext user, string culture);
    Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user);
}
