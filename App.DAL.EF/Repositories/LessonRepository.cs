using App.Contracts.DAL;
using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class LessonRepository(AppDbContext dbContext) : BaseRepository<Lesson>(dbContext), ILessonRepository
{
    public Task<List<Lesson>> AllWithProgramAsync(Guid? coachingProgramId = null)
    {
        var query = RepositoryDbSet
            .AsNoTracking()
            .Include(x => x.CoachingProgram)
            .AsQueryable();

        if (coachingProgramId.HasValue)
        {
            query = query.Where(x => x.CoachingProgramId == coachingProgramId.Value);
        }

        return query
            .OrderByDescending(x => x.ScheduledAtUtc)
            .ToListAsync();
    }

    public Task<Lesson?> FindWithProgramAsync(Guid id) =>
        RepositoryDbSet
            .Include(x => x.CoachingProgram)
            .FirstOrDefaultAsync(x => x.Id == id);
}
