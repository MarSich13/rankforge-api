using App.Contracts.DAL;
using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class GameRepository(AppDbContext dbContext) : BaseRepository<Game>(dbContext), IGameRepository
{
    public Task<List<Game>> AllOrderedAsync() =>
        RepositoryDbSet
            .AsNoTracking()
            .OrderBy(x => x.Slug)
            .ToListAsync();

    public Task<Game?> FindWithProgramsAsync(Guid id) =>
        RepositoryDbSet
            .Include(x => x.CoachingPrograms)
            .FirstOrDefaultAsync(x => x.Id == id);
}
