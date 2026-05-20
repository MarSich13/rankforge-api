using App.Domain;

namespace App.Contracts.DAL;

public interface ICoachingProgramRepository : IBaseRepository<CoachingProgram>
{
    Task<List<CoachingProgram>> AllWithGameAndCoachAsync();
    Task<CoachingProgram?> FindWithGameAndCoachAsync(Guid id);
    Task<CoachingProgram?> FindWithDependenciesAsync(Guid id);
}
