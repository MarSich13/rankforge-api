using App.Contracts.DAL;
using App.DAL.EF.Repositories;

namespace App.DAL.EF;

public class AppUnitOfWork(AppDbContext dbContext) : IAppUnitOfWork
{
    private IGameRepository? _games;
    private ICoachingProgramRepository? _coachingPrograms;
    private ILessonRepository? _lessons;

    public IGameRepository Games => _games ??= new GameRepository(dbContext);
    public ICoachingProgramRepository CoachingPrograms => _coachingPrograms ??= new CoachingProgramRepository(dbContext);
    public ILessonRepository Lessons => _lessons ??= new LessonRepository(dbContext);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
