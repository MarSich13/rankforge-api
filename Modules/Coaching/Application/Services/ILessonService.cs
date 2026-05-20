using App.DTO.v1;

namespace App.Modules.Coaching.Application.Services;

internal interface ILessonService
{
    Task<IReadOnlyList<LessonDto>> GetAllAsync(string culture, Guid? coachingProgramId = null);
    Task<LessonEditDto?> GetAsync(Guid id);
    Task<LessonEditDto> CreateAsync(LessonCreateDto dto);
    Task<LessonDto?> UpdateAsync(Guid id, LessonUpdateDto dto, string culture);
    Task<DeleteCommandResult> DeleteAsync(Guid id);
}
