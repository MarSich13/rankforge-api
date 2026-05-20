using App.Contracts.DAL;
using App.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class BaseRepository<TEntity>(AppDbContext dbContext) : IBaseRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly AppDbContext DbContext = dbContext;
    protected readonly DbSet<TEntity> RepositoryDbSet = dbContext.Set<TEntity>();

    public virtual Task<TEntity?> FindAsync(Guid id) =>
        RepositoryDbSet.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public virtual Task<TEntity?> FindTrackingAsync(Guid id) =>
        RepositoryDbSet.FirstOrDefaultAsync(x => x.Id == id);

    public virtual Task<List<TEntity>> AllAsync() =>
        RepositoryDbSet.AsNoTracking().ToListAsync();

    public void Add(TEntity entity) => RepositoryDbSet.Add(entity);

    public void Remove(TEntity entity) => RepositoryDbSet.Remove(entity);
}
