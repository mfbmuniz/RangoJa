using Microsoft.EntityFrameworkCore;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities.Base;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public class Repository<TEntity>(RangoJaDbContext context) : IRepository<TEntity> where TEntity : BaseEntity
{
    public async Task<TEntity?> GetByIdAsync(
        long id,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var query = context.Set<TEntity>().AsNoTracking();
        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        return await query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        var query = context.Set<TEntity>().AsNoTracking();
        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        return await query.ToListAsync(cancellationToken);
    }

    public void Insert(TEntity entity)
    {
        context.Set<TEntity>().Add(entity);
    }

    public void Update(TEntity entity)
    {
        context.Set<TEntity>().Update(entity);
    }

    public void SoftDelete(TEntity entity)
    {
        context.Set<TEntity>().Remove(entity);
    }

    public void HardDelete(TEntity entity)
    {
        context.HardDelete(entity);
    }

    public void Restore(TEntity entity)
    {
        entity.DeletedAt = null;
        context.Set<TEntity>().Update(entity);
    }
}
