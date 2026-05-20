using App.DTO.v1;

namespace App.Modules.Coaching.Application.Services;

internal interface ICoachingProgramService
{
    Task<CoachingProgramEditDto?> GetAsync(Guid id);
    Task<IReadOnlyList<CoachingProgramDto>> GetAllAsync(string culture);
    Task<CoachingProgramEditDto> CreateAsync(CoachingProgramCreateDto dto);
    Task<CoachingProgramDto?> UpdateAsync(Guid id, CoachingProgramUpdateDto dto, string culture);
    Task<DeleteCommandResult> DeleteAsync(Guid id);
}
