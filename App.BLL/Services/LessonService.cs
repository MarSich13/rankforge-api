using App.BLL.Contracts;
using App.BLL.Mappers;
using App.Contracts.DAL;
using App.Domain;
using App.DTO.v1;

namespace App.BLL.Services;

public class LessonService(IAppUnitOfWork unitOfWork) : ILessonService
{
    public async Task<IReadOnlyList<LessonDto>> GetAllAsync(string culture, Guid? coachingProgramId = null)
    {
        var lessons = await unitOfWork.Lessons.AllWithProgramAsync(coachingProgramId);
        return lessons.Select(x => x.ToDto(culture)).ToList();
    }

    public async Task<LessonEditDto?> GetAsync(Guid id)
    {
        var lesson = await unitOfWork.Lessons.FindWithProgramAsync(id);
        return lesson?.ToEditDto();
    }

    public async Task<LessonEditDto> CreateAsync(LessonCreateDto dto)
    {
        var lesson = new Lesson
        {
            CoachingProgramId = dto.CoachingProgramId,
            Content = dto.Content,
            ScheduledAtUtc = dto.ScheduledAtUtc
        };
        lesson.Title.Apply(dto.Title);

        unitOfWork.Lessons.Add(lesson);
        await unitOfWork.SaveChangesAsync();

        return lesson.ToEditDto();
    }

    public async Task<LessonDto?> UpdateAsync(Guid id, LessonUpdateDto dto, string culture)
    {
        var lesson = await unitOfWork.Lessons.FindWithProgramAsync(id);
        if (lesson is null) return null;

        lesson.CoachingProgramId = dto.CoachingProgramId;
        lesson.Content = dto.Content;
        lesson.ScheduledAtUtc = dto.ScheduledAtUtc;
        lesson.Title.Apply(dto.Title);
        lesson.UpdatedAtUtc = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync();

        lesson = await unitOfWork.Lessons.FindWithProgramAsync(id);
        return lesson?.ToDto(culture);
    }

    public async Task<DeleteResult> DeleteAsync(Guid id)
    {
        var lesson = await unitOfWork.Lessons.FindTrackingAsync(id);
        if (lesson is null) return DeleteResult.NotFound;

        unitOfWork.Lessons.Remove(lesson);
        await unitOfWork.SaveChangesAsync();
        return DeleteResult.Deleted;
    }
}
