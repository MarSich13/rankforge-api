using App.DTO.v1;

namespace App.BLL.Contracts;

public interface ICoachingProgramService
{
    Task<CoachingProgramEditDto?> GetAsync(Guid id);
    Task<IReadOnlyList<CoachingProgramDto>> GetAllAsync(string culture);
    Task<CoachingProgramEditDto> CreateAsync(CoachingProgramCreateDto dto);
    Task<CoachingProgramDto?> UpdateAsync(Guid id, CoachingProgramUpdateDto dto, string culture);
    Task<DeleteResult> DeleteAsync(Guid id);
}
