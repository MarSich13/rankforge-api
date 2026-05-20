using App.Domain;

namespace App.Contracts.DAL;

public interface ILessonRepository : IBaseRepository<Lesson>
{
    Task<List<Lesson>> AllWithProgramAsync(Guid? coachingProgramId = null);
    Task<Lesson?> FindWithProgramAsync(Guid id);
}
