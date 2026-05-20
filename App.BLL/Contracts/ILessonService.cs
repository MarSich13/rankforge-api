using App.DTO.v1;

namespace App.BLL.Contracts;

public interface ILessonService
{
    Task<IReadOnlyList<LessonDto>> GetAllAsync(string culture, Guid? coachingProgramId = null);
    Task<LessonEditDto?> GetAsync(Guid id);
    Task<LessonEditDto> CreateAsync(LessonCreateDto dto);
    Task<LessonDto?> UpdateAsync(Guid id, LessonUpdateDto dto, string culture);
    Task<DeleteResult> DeleteAsync(Guid id);
}
