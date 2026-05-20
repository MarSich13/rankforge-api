using App.Domain.Common;

namespace App.Contracts.DAL;

public interface IBaseRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> FindAsync(Guid id);
    Task<TEntity?> FindTrackingAsync(Guid id);
    Task<List<TEntity>> AllAsync();
    void Add(TEntity entity);
    void Remove(TEntity entity);
}
