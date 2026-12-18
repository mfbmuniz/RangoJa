using RangoJa.Domain.Entities.Base;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(
        long id,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default);
    void Insert(TEntity entity);
    void Update(TEntity entity);
    void SoftDelete(TEntity entity);
    void HardDelete(TEntity entity);
    void Restore(TEntity entity);
}
