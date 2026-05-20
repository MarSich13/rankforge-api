using App.Contracts.DAL;
using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class CoachingProgramRepository(AppDbContext dbContext)
    : BaseRepository<CoachingProgram>(dbContext), ICoachingProgramRepository
{
    public Task<List<CoachingProgram>> AllWithGameAndCoachAsync() =>
        RepositoryDbSet
            .AsNoTracking()
            .Include(x => x.Game)
            .Include(x => x.Coach)
            .OrderBy(x => x.Game.Slug)
            .ToListAsync();

    public Task<CoachingProgram?> FindWithGameAndCoachAsync(Guid id) =>
        RepositoryDbSet
            .Include(x => x.Game)
            .Include(x => x.Coach)
            .FirstOrDefaultAsync(x => x.Id == id);

    public Task<CoachingProgram?> FindWithDependenciesAsync(Guid id) =>
        RepositoryDbSet
            .Include(x => x.Lessons)
            .Include(x => x.Enrollments)
            .FirstOrDefaultAsync(x => x.Id == id);
}
