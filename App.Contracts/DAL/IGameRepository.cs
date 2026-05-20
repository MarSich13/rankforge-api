using App.Domain;

namespace App.Contracts.DAL;

public interface IGameRepository : IBaseRepository<Game>
{
    Task<List<Game>> AllOrderedAsync();
    Task<Game?> FindWithProgramsAsync(Guid id);
}
