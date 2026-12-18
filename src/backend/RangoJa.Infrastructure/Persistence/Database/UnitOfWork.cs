using RangoJa.Core.Interfaces.Repositories;

namespace RangoJa.Infrastructure.Persistence.Database;

public sealed class UnitOfWork(RangoJaDbContext db) : IUnitOfWork
{
    public Task SaveAsync()
    {
        return db.SaveChangesAsync();
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
    {
        if (db.Database.CurrentTransaction is not null)
        {
            var nestedResult = await operation();
            await db.SaveChangesAsync();
            return nestedResult;
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        var result = await operation();
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return result;
    }
}
