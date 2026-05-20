namespace App.Contracts.DAL;

public interface IAppUnitOfWork
{
    IGameRepository Games { get; }
    ICoachingProgramRepository CoachingPrograms { get; }
    ILessonRepository Lessons { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
